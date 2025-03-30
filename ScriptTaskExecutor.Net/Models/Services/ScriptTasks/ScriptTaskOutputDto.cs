using ScriptTaskExecutor.Net.Models.ScriptExecutor;

namespace ScriptTaskExecutor.Net.Models.Services.ScriptTasks
{
    public class ScriptTaskOutputDto
    {
        public ScriptTaskDto ScriptTask { get; set; }
        public List<InputVarValueDto> InputValues {  get; set; }
        public List<ExecVariableDto> OutputVariables { get; set; } = new();
    }
}
