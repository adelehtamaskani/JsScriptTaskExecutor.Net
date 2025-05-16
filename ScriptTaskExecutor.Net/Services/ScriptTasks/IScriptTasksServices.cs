using ScriptTaskExecutor.Net.Helpers.Results;

namespace ScriptTaskExecutor.Net.Services.ScriptTasks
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
