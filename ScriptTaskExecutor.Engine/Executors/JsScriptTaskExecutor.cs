
using Microsoft.ClearScript;
using Microsoft.ClearScript.V8;
using Microsoft.Extensions.Logging;
using ScriptTaskExecutor.Engine.DataTypes;
using ScriptTaskExecutor.Engine.Models;
using System.Collections;
using System.Collections.Concurrent;
using System.Text.Json;

namespace ScriptTaskExecutor.Engine.Executors
{
    /// <summary>
    /// Executes JavaScript scripts inside an isolated ClearScript V8 engine with strongly-typed I/O,
    /// library sandboxing, memory/stack limits, and interrupt-based timeout enforcement.
    /// </summary>
    /// <remarks>
    /// Each execution creates a fresh <see cref="V8ScriptEngine"/> constrained by <see cref="ScriptTaskSettings"/>
    /// so untrusted or long-running scripts cannot leak state, exhaust host memory, or escape the configured library directory.
    /// </remarks>
    public class JsScriptTaskExecutor(ILogger<JsScriptTaskExecutor> logger, ScriptTaskSettings settings) : IScriptTaskExecutor
    {
        private readonly ScriptTaskSettings _settings = settings;
        private readonly ConcurrentDictionary<string, CachedLibrary> _libraryCache = new(StringComparer.OrdinalIgnoreCase);

        private sealed record CachedLibrary(DateTime LastWriteTimeUtc, string Code);

        /// <summary>
        /// Executes the JavaScript script specified in <paramref name="context"/> and returns validated output variables.
        /// </summary>
        /// <param name="context">
        /// Contains the script to execute, input and output variable definitions, optional library filenames, and timeout settings.
        /// </param>
        /// <param name="cancellationToken">
        /// Optional external cancellation token; triggers <see cref="V8ScriptEngine.Interrupt"/> if canceled during execution.
        /// </param>
        /// <returns>
        /// A dictionary mapping each declared output variable name to its converted .NET value.
        /// </returns>
        /// <exception cref="OperationCanceledException">
        /// Thrown when script execution exceeds <see cref="ScriptExecutionContext.TimeoutMs"/> or is canceled via <paramref name="cancellationToken"/>.
        /// </exception>
        /// <exception cref="UnauthorizedAccessException">
        /// Thrown when a requested library path attempts to escape <see cref="ScriptTaskSettings.LibrariesPath"/>.
        /// </exception>
        /// <exception cref="FileNotFoundException">
        /// Thrown when a specified library file does not exist in the configured library folder.
        /// </exception>
        /// <exception cref="ScriptEngineException">
        /// Thrown when JavaScript compilation or runtime execution fails.
        /// </exception>
        /// <remarks>
        /// <b>Important:</b> Any JavaScript variable you expect to retrieve as an output variable must be declared with <c>var</c>
        /// (or assigned to <c>globalThis</c>) so it is attached to the global object accessible via <c>engine.Script</c>.
        /// </remarks>
        public async Task<Dictionary<string, object?>> ExecuteScript(
            ScriptExecutionContext context,
            CancellationToken cancellationToken = default)
        {
            var results = new Dictionary<string, object?>();

            // Constrain V8 heap and stack usage so a runaway script cannot OOM or stack-overflow the host process.
            var constraints = new V8RuntimeConstraints
            {
                MaxOldSpaceSize = _settings.MaxHeapSizeMb,
                MaxNewSpaceSize = _settings.MaxYoungSpaceSizeMb
            };

            using var engine = new V8ScriptEngine(constraints);
            engine.MaxRuntimeStackUsage = (UIntPtr)_settings.MaxStackUsageBytes;

            InjectInputVariables(context.Inputs, engine);
            if (context.DynamicInputs != null && context.DynamicInputs.Count > 0)
            {
                InjectDynamicInputVariables(context.DynamicInputs, engine);
            }

            try
            {
                // Validate and load whitelisted JS libraries before executing the user script.
                if (context.Libraries != null && context.Libraries.Count > 0)
                {
                    var validatedPaths = ValidateLibraries(context.Libraries);

                    foreach (var fullPath in validatedPaths)
                    {
                        var libCode = await GetLibraryCodeAsync(fullPath, cancellationToken);
                        engine.Execute(libCode);
                    }
                }

                // Link caller cancellation with the configured execution timeout and wire both to V8's Interrupt().
                using var timeoutCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
                if (context.TimeoutMs > 0)
                {
                    timeoutCts.CancelAfter(context.TimeoutMs);
                }

                using var interruptRegistration = timeoutCts.Token.Register(() =>
                {
                    try
                    {
                        // Interrupt() immediately aborts V8 execution instead of leaving a runaway thread spinning.
                        engine.Interrupt();
                    }
                    catch (ObjectDisposedException)
                    {
                        // Engine was already disposed before the timer or cancellation fired.
                    }
                });

                try
                {
                    await Task.Run(() => engine.Execute(context.Script), timeoutCts.Token);
                }
                catch (ScriptInterruptedException ex)
                {
                    if (cancellationToken.IsCancellationRequested)
                    {
                        throw new OperationCanceledException("Script execution was canceled.", ex, cancellationToken);
                    }

                    throw new OperationCanceledException(
                        $"Script execution exceeded the timeout of {context.TimeoutMs}ms.",
                        ex,
                        timeoutCts.Token);
                }

                // Extract and validate declared output variables from the V8 global scope.
                foreach (var (name, type) in context.Outputs)
                {
                    results[name] = ReadOutputVariable(engine, name, type);
                }

                // Extract schema-less dynamic output variables without strict type enforcement.
                if (context.DynamicOutputs != null)
                {
                    foreach (var name in context.DynamicOutputs)
                    {
                        results[name] = ReadOutputVariable(engine, name, DataTypesEnum.Dynamic);
                    }
                }

                return results;
            }
            catch (OperationCanceledException)
            {
                logger.LogError("Script execution timed out or was canceled after {TimeoutMs}ms.\n{Script}", context.TimeoutMs, context.Script);
                throw;
            }
            catch (ScriptEngineException ex)
            {
                logger.LogError(ex, "Script error: {Message}\n{Script}", ex.Message, context.Script);
                throw;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Unexpected error during script execution: {Message}\n{Script}", ex.Message, context.Script);
                throw;
            }
        }

        /// <summary>
        /// Resolves and validates each requested library filename against <see cref="ScriptTaskSettings.LibrariesPath"/>,
        /// guarding against path traversal, disallowed extensions, and oversized files.
        /// </summary>
        private List<string> ValidateLibraries(List<string> libraries)
        {
            if (string.IsNullOrWhiteSpace(_settings.LibrariesPath))
            {
                throw new InvalidOperationException("LibrariesPath must be configured when loading script libraries.");
            }

            // Append a trailing separator so sibling directories like "Libraries_Secret" cannot bypass StartsWith().
            var baseDir = Path.GetFullPath(_settings.LibrariesPath)
                .TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar)
                + Path.DirectorySeparatorChar;

            var resolvedPaths = new List<string>(libraries.Count);

            foreach (var file in libraries)
            {
                if (string.IsNullOrWhiteSpace(file) || Path.IsPathRooted(file))
                {
                    throw new UnauthorizedAccessException($"Access to library path '{file}' is denied.");
                }

                var fullPath = Path.GetFullPath(Path.Combine(baseDir, file));
                if (!fullPath.StartsWith(baseDir, StringComparison.OrdinalIgnoreCase))
                {
                    throw new UnauthorizedAccessException($"Access to library path '{file}' is denied.");
                }

                if (!File.Exists(fullPath))
                    throw new FileNotFoundException($"Library file not found: {fullPath}");

                var ext = Path.GetExtension(fullPath);
                if (!_settings.AllowedExtensions.Contains(ext, StringComparer.OrdinalIgnoreCase))
                    throw new InvalidOperationException(
                        $"Library '{file}' has unsupported extension '{ext}'. Allowed: {string.Join(", ", _settings.AllowedExtensions)}");

                var fileSize = new FileInfo(fullPath).Length;
                if (fileSize > _settings.MaxFileSizeBytes)
                    throw new InvalidOperationException(
                        $"Library '{file}' exceeds max file size of {_settings.MaxFileSizeBytes} bytes (Actual: {fileSize}).");

                resolvedPaths.Add(fullPath);
            }

            return resolvedPaths;
        }

        /// <summary>
        /// Returns cached library source code when the file timestamp is unchanged, otherwise reloads from disk.
        /// </summary>
        private async Task<string> GetLibraryCodeAsync(string fullPath, CancellationToken cancellationToken)
        {
            var lastWriteUtc = File.GetLastWriteTimeUtc(fullPath);
            if (_libraryCache.TryGetValue(fullPath, out var cached) && cached.LastWriteTimeUtc == lastWriteUtc)
            {
                return cached.Code;
            }

            var code = await File.ReadAllTextAsync(fullPath, cancellationToken);
            _libraryCache[fullPath] = new CachedLibrary(lastWriteUtc, code);
            return code;
        }

        /// <summary>
        /// Reads and converts a single output variable from the V8 global scope, enforcing type compatibility
        /// unless <paramref name="expectedDataType"/> is <see cref="DataTypesEnum.Dynamic"/>.
        /// </summary>
        private static object? ReadOutputVariable(V8ScriptEngine engine, string name, DataTypesEnum expectedDataType)
        {
            try
            {
                var value = engine.Script.GetProperty(name);
                if (value == null)
                    return null;

                if (value is Undefined)
                    throw new Exception($"OutputVariable '{name}' is undefined.");

                if (expectedDataType == DataTypesEnum.Dynamic)
                {
                    return ScriptResultConverter.ToNativeObject(value, null);
                }

                var expectedType = DataTypeHelper.GetSystemType(expectedDataType)
                    ?? throw new Exception($"Unknown type '{expectedDataType}' for '{name}'");

                if (DataTypeHelper.IsCompatibleType(expectedType, value))
                {
                    return ScriptResultConverter.ToNativeObject(value, expectedDataType);
                }

                throw new Exception($"Type mismatch for '{name}'. Expected: {expectedType.Name}, Got: {value.GetType().Name}");
            }
            catch (ScriptEngineException)
            {
                throw new Exception($"OutputVariable '{name}' not found in the script.");
            }
        }

        /// <summary>
        /// Injects typed .NET input values into the V8 global scope, converting complex objects and lists
        /// into native JavaScript objects and arrays.
        /// </summary>
        private static void InjectInputVariables(
            Dictionary<string, (DataTypesEnum Type, object? DefaultValue)> inputVariables,
            V8ScriptEngine engine)
        {
            foreach (var (name, (type, value)) in inputVariables)
            {
                switch (type)
                {
                    case DataTypesEnum.Object when value != null:
                        InjectViaJsonParse(engine, name, value);
                        break;

                    case DataTypesEnum.List when value is IEnumerable list:
                        var arrayFrom = engine.Evaluate("Array.from") as ScriptObject;
                        engine.Script[name] = arrayFrom?.Invoke(false, list.Cast<object>().ToList());
                        break;

                    case DataTypesEnum.Dynamic:
                        InjectDynamicValue(engine, name, value);
                        break;

                    default:
                        engine.Script[name] = value;
                        break;
                }
            }
        }

        /// <summary>
        /// Injects schema-less .NET input values into the V8 global scope.
        /// </summary>
        private static void InjectDynamicInputVariables(
            Dictionary<string, object?> dynamicInputs,
            V8ScriptEngine engine)
        {
            foreach (var (name, value) in dynamicInputs)
            {
                InjectDynamicValue(engine, name, value);
            }
        }

        /// <summary>
        /// Injects an untyped .NET value into V8, passing primitives directly and serializing complex
        /// structures via <c>JSON.parse</c>.
        /// </summary>
        private static void InjectDynamicValue(V8ScriptEngine engine, string name, object? value)
        {
            if (value == null || value is string or bool or byte or sbyte or short or ushort
                or int or uint or long or ulong or float or double or decimal)
            {
                engine.Script[name] = value;
                return;
            }

            InjectViaJsonParse(engine, name, value);
        }

        /// <summary>
        /// Serializes a .NET value to JSON and passes it directly to <c>JSON.parse</c> to avoid string-escaping bugs.
        /// </summary>
        private static void InjectViaJsonParse(V8ScriptEngine engine, string name, object value)
        {
            var json = JsonSerializer.Serialize(value);
            var jsonParse = engine.Evaluate("JSON.parse") as ScriptObject;
            engine.Script[name] = jsonParse?.Invoke(false, json);
        }
    }
}
