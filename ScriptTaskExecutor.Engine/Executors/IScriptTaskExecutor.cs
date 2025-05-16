using ScriptTaskExecutor.Engine.Models;

namespace ScriptTaskExecutor.Engine.Executors
{
    public interface IScriptTaskExecutor
    {
        Dictionary<string, object?> ExecuteScript(ScriptExecutionContext context);
    }
}
