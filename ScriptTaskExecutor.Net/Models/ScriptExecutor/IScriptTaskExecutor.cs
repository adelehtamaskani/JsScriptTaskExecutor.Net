using ScriptTaskExecutor.Net.Models.DataTypes;

namespace ScriptTaskExecutor.Net.Models.ScriptExecutor
{
    public interface IScriptTaskExecutor
    {
        Dictionary<string, object?> ExecuteScript(
            string script,
            Dictionary<string, (DataTypesEnum Type, object? DefaultValue)> inputVariables,
            Dictionary<string, DataTypesEnum> outputVariables,
            List<string>? libraryFiles = null,
            int timeoutMs=30);
    }
}
