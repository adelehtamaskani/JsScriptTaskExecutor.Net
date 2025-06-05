
namespace ScriptTaskExecutor.Net.Services.ScriptTasks
{
    public class ScriptTaskDto
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public string Statement { get; set; }
        
        public List<VariableDto> Variables { get; set; } = new ();
        public List<string>? Libraries { get; set; }
    }
}
