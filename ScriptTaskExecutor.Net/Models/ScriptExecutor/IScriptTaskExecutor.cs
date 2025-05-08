using ScriptTaskExecutor.Net.Models.DataTypes;

namespace ScriptTaskExecutor.Net.Models.ScriptExecutor
{
    public interface IScriptTaskExecutor
    {
        Dictionary<string, object?> ExecuteScript(ScriptExecutionContext context);
    }
}
