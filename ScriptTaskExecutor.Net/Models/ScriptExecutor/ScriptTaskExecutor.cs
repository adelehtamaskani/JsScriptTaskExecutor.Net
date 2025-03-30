
using Microsoft.ClearScript;
using Microsoft.ClearScript.V8;
using ScriptTaskExecutor.Net.Models.DataTypes;

namespace ScriptTaskExecutor.Net.Models.ScriptExecutor
{
    public class ScriptTaskExecutor(ILogger<ScriptTaskExecutor> logger)
    {
        public Dictionary<string, object?> ExecuteScript(
            string script,
            Dictionary<string, (DataTypesEnum Type, object? DefaultValue)> inputVariables,
            Dictionary<string, DataTypesEnum> outputVariables,
            int timeoutMs)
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
