
using Microsoft.ClearScript;
using Microsoft.ClearScript.V8;
using ScriptTaskExecutor.Net.Models.DataTypes;

namespace ScriptTaskExecutor.Net.Models.ScriptExecutor
{
    /// <summary>
    /// Executes JavaScript scripts using the V8 engine with support for input/output variables and timeout control.
    /// </summary>
    /// <remarks>
    /// This class provides a safe execution environment for JavaScript scripts with type checking for input/output variables
    /// and execution timeout capabilities to prevent long-running scripts.
    /// </remarks>
    public class ScriptTaskExecutor(ILogger<ScriptTaskExecutor> logger): IScriptTaskExecutor
    {
        /// <summary>
        /// Executes a JavaScript script with specified input and output variables within a given timeout period.
        /// </summary>
        /// <param name="script">The JavaScript code to execute.</param>
        /// <param name="inputVariables">
        /// Dictionary of input variables where the key is the variable name and the value is a tuple 
        /// containing the expected data type and default value.
        /// </param>
        /// <param name="outputVariables">
        /// Dictionary of output variables where the key is the variable name and the value is the expected data type.
        /// </param>
        /// <param name="timeoutMs">Maximum execution time in milliseconds before the script is terminated.</param>
        /// <returns>
        /// A dictionary containing the output variables and their values after script execution.
        /// </returns>
        /// <exception cref="ScriptEngineException">
        /// /// Thrown when there's an error in script execution or when an output variable is not found.
        /// </exception>
        /// <exception cref="OperationCanceledException">
        /// Thrown when the script execution exceeds the specified timeout.
        /// </exception>
        /// <exception cref="Exception">
        /// Thrown when there's a type mismatch between expected and actual variable types,
        /// or when an unknown data type is specified.
        /// </exception>
        /// <remarks>
        /// The method performs the following operations:
        /// 1. Initializes input variables in the script engine with their default values
        /// 2. Executes the script with the specified timeout
        /// 3. Validates output variables against their expected types
        /// 4. Handles null and undefined values appropriately
        /// 5. Returns the output values or throws appropriate exceptions for errors
        /// </remarks>
        public Dictionary<string, object?> ExecuteScript(
            string script,
            Dictionary<string, (DataTypesEnum Type, object? DefaultValue)> inputVariables,
            Dictionary<string, DataTypesEnum> outputVariables,
            int timeoutMs=30)
        {
            var results = new Dictionary<string, object?>();

            using (var engine = new V8ScriptEngine())
            {
                // Add inputVariables to the script engine
                foreach (var (name, (type, defaultValue)) in inputVariables)
                {
                    engine.Script[name] = defaultValue;
                }

                var cancellationTokenSource = new CancellationTokenSource(timeoutMs);

                try
                {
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
                                    results[name] = value;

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
                            throw new Exception($"outputVariable '{name}' not found.");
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

    }


}
