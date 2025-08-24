
using Microsoft.ClearScript;
using Microsoft.ClearScript.V8;
using Microsoft.Extensions.Logging;
using ScriptTaskExecutor.Engine.DataTypes;
using ScriptTaskExecutor.Engine.Models;
using System.Collections;
using System.Text.Json;
using System.Threading.Tasks;

namespace ScriptTaskExecutor.Engine.Executors
{
    /// <summary>
    /// Executes JavaScript scripts using the V8 engine with support for input/output variables and timeout control.
    /// </summary>
    /// <remarks>
    /// This class provides a safe execution environment for JavaScript scripts with type checking for input/output variables
    /// and execution timeout capabilities to prevent long-running scripts.
    /// </remarks>
    public class JsScriptTaskExecutor(ILogger<JsScriptTaskExecutor> logger, ScriptTaskSettings settings): IScriptTaskExecutor
    {
        private readonly ScriptTaskSettings _settings = settings;
        /// <summary>
        /// Executes JavaScript scripts using the V8 engine with support for input/output variables, library injection, and timeout control.
        /// </summary>
        /// <param name="context">
        /// Contains the script to execute, input and output variables, optional library files, and execution timeout settings.
        /// </param>
        /// <returns>
        /// A dictionary containing the output variables and their values after script execution.
        /// </returns>
        /// <exception cref="ScriptEngineException">
        /// /// Thrown when there's an error in get value of outputVariable after script execution.
        /// </exception>
        /// <exception cref="OperationCanceledException">
        /// Thrown when the script execution exceeds the specified timeout.
        /// </exception>
        /// <exception cref="FileNotFoundException">
        /// Thrown when one of the specified library files does not exist in the configured library folder.
        /// </exception>
        /// <exception cref="Exception">
        /// Thrown when there's a type mismatch between expected and actual variable types,
        /// or when an unknown data type is specified.
        /// </exception>
        /// <remarks>
        /// This class provides a safe execution environment for JavaScript scripts with type checking for input/output variables,
        /// support for reusable script libraries, and execution timeout capabilities to prevent long-running scripts.
        /// The method performs the following operations:
        /// 1. Initializes input variables in the script engine with their default values
        /// 2. Load JavaScript library files before executing the script
        /// 3. Executes the script with the specified timeout
        /// 4. Validates output variables against their expected types
        /// 5. Handles null and undefined values appropriately
        /// 6. Returns the output values or throws appropriate exceptions for errors
        /// <b>Important:</b> Any JavaScript variable you expect to retrieve as an output variable must be declared with <c>var</c>.
        /// In JavaScript, <c>let</c> and <c>const</c> are block-scoped and are not attached to the global object, so they cannot
        /// be accessed from C# via <c>engine.Script</c>.  
        /// 
        /// Example (works):
        /// <code>
        /// var result = inputValue * 2;
        /// </code>
        /// 
        /// Example (will not work):
        /// <code>
        /// let result = inputValue * 2;
        /// const result = inputValue * 2;
        /// </code>
        /// 
        /// If you must use <c>let</c> or <c>const</c>, explicitly assign the value to <c>globalThis</c>:
        /// <code>
        /// let result = inputValue * 2;
        /// globalThis.result = result;
        /// </code>
        /// </remarks>
        public async Task<Dictionary<string, object?>> ExecuteScript(ScriptExecutionContext context)
        {
            var results = new Dictionary<string, object?>();

            using var engine = new V8ScriptEngine();

            // Inject input variables
            InjectInputVariables(context.Inputs, engine);

            try
            {
                // Inject libraries
                if (context.Libraries != null)
                {
                    ValidateLibraries(context.Libraries);

                    foreach (var file in context.Libraries)
                    {
                        var fullPath = Path.Combine(_settings.LibrariesPath, file);
                        var libCode = File.ReadAllText(fullPath);
                        engine.Execute(libCode);
                    }
                }

                // Execute main script
                // Use Task.Run to allow cancellation with timeout
                var execTask = Task.Run(() =>
                {
                    engine.Execute(context.Script);
                });

                // Wait for the task with timeout
                if (!execTask.Wait(context.TimeoutMs))
                {
                    throw new OperationCanceledException($"Script Execution exceeded the timeout of {context.TimeoutMs}ms.");
                }

                // Extract output variables
                foreach (var (name, type) in context.Outputs)
                {
                    try
                    {
                        var value = engine.Script.GetProperty(name);
                        if (value == null)
                        {
                            results[name] = null;
                            continue;
                        }

                        if (value is Undefined)
                            throw new Exception($"OutputVariable '{name}' is undefined.");

                        var expectedType = DataTypeHelper.GetSystemType(type)
                            ?? throw new Exception($"Unknown type '{type}' for '{name}'");

                        if (DataTypeHelper.IsCompatibleType(expectedType, value))
                        {
                            results[name] = ScriptResultConverter.ToNativeObject(value, type);
                        }
                        else
                        {
                            throw new Exception($"Type mismatch for '{name}'. Expected: {expectedType.Name}, Got: {value.GetType().Name}");
                        }
                    }
                    catch (ScriptEngineException)
                    {
                        throw new Exception($"OutputVariable '{name}' not found in the script.");
                    }
                }

                return results;
            }
            catch (ScriptEngineException ex)
            {
                logger.LogError(ex, $"Script error: {ex.Message}\n{context.Script}");
                throw;
            }
            catch (OperationCanceledException)
            {
                logger.LogError($"Script execution timed out after {context.TimeoutMs}ms.\n{context.Script}");
                throw;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, $"Unexpected error during script execution: {ex.Message}\n{context.Script}");
                throw;
            }
        }

        private void ValidateLibraries(List<string> libraries)
        {
            foreach (var file in libraries)
            {
                var fullPath = Path.Combine(_settings.LibrariesPath, file);

                // check file exsitence
                if (!File.Exists(fullPath))
                    throw new FileNotFoundException($"Library file not found: {fullPath}");

                // check file extenstion
                var ext = Path.GetExtension(fullPath);
                if (!_settings.AllowedExtensions.Contains(ext, StringComparer.OrdinalIgnoreCase))
                    throw new InvalidOperationException(
                        $"Library '{file}' has unsupported extension '{ext}.' Allowed: {string.Join(", ", _settings.AllowedExtensions)}");

                // check file size
                var fileSize = new FileInfo(fullPath).Length;
                if (fileSize > _settings.MaxFileSize)
                    throw new InvalidOperationException(
                        $"Library '{file}' exceeds max file size of {_settings.MaxFileSize} bytes (Actual: {fileSize}.)");
            }
        }

        private static void InjectInputVariables(Dictionary<string, (DataTypesEnum Type, object? DefaultValue)> inputVariables, V8ScriptEngine engine)
        {
            foreach (var (name, (type, value)) in inputVariables)
            {
                switch (type)
                {
                    case DataTypesEnum.Object when value != null:
                        // Convert C# object -> JSON -> JS object
                        var json = JsonSerializer.Serialize(value);
                        var escapedJson = json.Replace("\\", "\\\\").Replace("'", "\\'");
                        engine.Script[name] = engine.Evaluate($"JSON.parse('{escapedJson}')");
                        break;

                    case DataTypesEnum.List when value is IEnumerable list:
                        // Convert List<T> to JS array
                        var arrayFrom = engine.Evaluate("Array.from") as ScriptObject;
                        engine.Script[name] = arrayFrom?.Invoke(false, list.Cast<object>().ToList());
                        break;

                    default:
                        engine.Script[name] = value;
                        break;
                }
            }
            
        }
    
    }

}
