using ScriptTaskExecutor.Engine.Models;

namespace ScriptTaskExecutor.Engine.Executors
{
    public interface IScriptTaskExecutor
    {
        Task<Dictionary<string, object?>> ExecuteScript(ScriptExecutionContext context);
    }
}
