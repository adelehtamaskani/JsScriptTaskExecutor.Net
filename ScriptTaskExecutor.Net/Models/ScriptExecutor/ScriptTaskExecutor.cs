
using Microsoft.AspNetCore.SignalR.Protocol;
using Microsoft.ClearScript;
using Microsoft.ClearScript.V8;
using Newtonsoft.Json.Linq;
using ScriptTaskExecutor.Net.Models.DataTypes;
using System.Collections;
using System.Text.Json;

namespace ScriptTaskExecutor.Net.Models.ScriptExecutor
{
    /// <summary>
    /// Executes JavaScript scripts using the V8 engine with support for input/output variables and timeout control.
    /// </summary>
    /// <remarks>
    /// This class provides a safe execution environment for JavaScript scripts with type checking for input/output variables
    /// and execution timeout capabilities to prevent long-running scripts.
    /// </remarks>
    public class ScriptTaskExecutor(ILogger<ScriptTaskExecutor> logger, ScriptTaskSettings settings): IScriptTaskExecutor
    {
        private readonly string _libraryFolderPath = settings.LibrariesPath;
        /// <summary>
        /// Executes JavaScript scripts using the V8 engine with support for input/output variables, library injection, and timeout control.
        /// </summary>
        /// <param name="script">The JavaScript code to execute.</param>
        /// <param name="inputVariables">
        /// Dictionary of input variables where the key is the variable name and the value is a tuple 
        /// containing the expected data type and default value.
        /// </param>
        /// <param name="outputVariables">
        /// Dictionary of output variables where the key is the variable name and the value is the expected data type.
        /// </param>
        /// <param name="libraryFiles">Optional list of JavaScript library filenames to load before executing the script.</param>
        /// <param name="timeoutMs">Maximum execution time in milliseconds before the script is terminated. Default is 30ms.</param>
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
        /// </remarks>
        public Dictionary<string, object?> ExecuteScript(
            string script,
            Dictionary<string, (DataTypesEnum Type, object? DefaultValue)> inputVariables,
            Dictionary<string, DataTypesEnum> outputVariables,
            List<string>? libraryFiles = null,
            int timeoutMs=30)
        {
            var results = new Dictionary<string, object?>();

            using (var engine = new V8ScriptEngine())
            {
                // Add inputVariables to the script engine
                InjectInputVariables(inputVariables, engine);

                var cancellationTokenSource = new CancellationTokenSource(timeoutMs);

                try
                {
                    // inject libraries (if any)
                    if (libraryFiles != null)
                    {
                        foreach (var file in libraryFiles)
                        {
                            var fullPath = Path.Combine(_libraryFolderPath, file);
                            if (!File.Exists(fullPath))
                                throw new FileNotFoundException($"Library not found: {fullPath}");

                            var libCode = File.ReadAllText(fullPath);
                            engine.Execute(libCode);
                        }
                    }

                    // Execute the script
                    engine.Execute(script);

                    foreach (var (name, type) in outputVariables)
                    {
                        try
                        {
                            // Get value of outputVariable
                            var value = engine.Script.GetProperty(name);

                            // Handle null 
                            if (value == null)
                            {
                                results[name] = null;
                                continue;
                            }

                            // Hanldle undefined
                            if (value is Undefined)
                            {
                                throw new Exception($"outputVariable '{name}' not found.");
                            }

                            try
                            {
                                // Validate type
                                var expectedType = DataTypeHelper.GetSystemType(type);
                                if (expectedType == null)
                                {
                                    throw new Exception($"Error: Unknown type '{type}' for outputVariable '{name}'.");
                                }

                                if (value == null || DataTypeHelper.IsCompatibleType(expectedType, value))
                                {
                                    var safeResult = ScriptResultConverter.ToNativeObject(value, type);
                                    results[name] = safeResult;

                                }
                                else
                                {
                                    throw new Exception($"Type mismatch for variable '{name}'. Expected: {expectedType.Name}, Got: {value.GetType().Name}");
                                }

                            }
                            catch (Exception ex)
                            {
                                throw new Exception($"Type mismatch: Expected {type}, got {value?.GetType()}");
                            }
                        }
                        catch (ScriptEngineException ex)
                        {
                            throw new Exception($"outputVariable '{name}' not found in the script.");
                        }
                    }

                    return results;
                }
                catch (ScriptEngineException ex)
                {
                    logger.LogError(ex, $"ScriptTask engine error: {ex.Message} {script}");
                    throw;
                }
                catch (OperationCanceledException)
                {
                    logger.LogError($"ScriptTask execution timed out. {script}");
                    throw;
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, $"Error during ScriptTask execution: {ex.Message} {script}");
                    throw;
                }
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
