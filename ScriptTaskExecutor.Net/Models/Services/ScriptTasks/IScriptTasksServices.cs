using ScriptTaskExecutor.Net.Models.ScriptExecutor;
using ScriptTaskExecutor.Net.Results;

namespace ScriptTaskExecutor.Net.Models.Services.ScriptTasks
{
    public interface IScriptTasksServices
    {
        Task<Result> Add(ScriptTaskDto scriptTaskDto);
        Task<Result> Update(ScriptTaskDto scriptTaskDto);
        Task<Result> Delete(int id);
        Task<Result<ScriptTaskDto>> Get(int id);
        Task<Result<List<ScriptTaskDto>>> GetAll();
        Task<Result<ScriptTaskOutputDto>> Execute(int id, List<InputVarValueDto> inputVariables);
    }
}
