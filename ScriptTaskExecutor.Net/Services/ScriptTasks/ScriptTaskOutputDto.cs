using ScriptTaskExecutor.Engine.Models;

namespace ScriptTaskExecutor.Net.Services.ScriptTasks
{
    public class ScriptTaskOutputDto
    {
        public ScriptTaskDto ScriptTask { get; set; }
        public List<InputVarValueDto> InputValues { get; set; } = new();
        public List<ExecVariableDto> OutputVariables { get; set; } = new();
    }
}
