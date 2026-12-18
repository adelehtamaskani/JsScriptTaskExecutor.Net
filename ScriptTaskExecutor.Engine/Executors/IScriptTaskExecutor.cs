using ScriptTaskExecutor.Engine.Models;

namespace ScriptTaskExecutor.Engine.Executors
{
    /// <summary>
    /// Defines a contract for executing script tasks within a controlled, sandboxed environment.
    /// </summary>
    public interface IScriptTaskExecutor
    {
        /// <summary>
        /// Executes the script defined in <paramref name="context"/> and returns validated output variables.
        /// </summary>
        /// <param name="context">The execution context containing the script, inputs, expected outputs, libraries, and timeout.</param>
        /// <param name="cancellationToken">Optional token to cancel script execution externally.</param>
        /// <returns>A dictionary mapping output variable names to their converted .NET values.</returns>
        Task<Dictionary<string, object?>> ExecuteScript(ScriptExecutionContext context, CancellationToken cancellationToken = default);
    }
}
