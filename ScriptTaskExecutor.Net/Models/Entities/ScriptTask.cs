namespace ScriptTaskExecutor.Net.Models.Entities
{
    public class ScriptTask
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Statement { get; set; }
        public ICollection<ScriptTaskVariable> ScriptTaskVariables { get; set; }
    }
}
