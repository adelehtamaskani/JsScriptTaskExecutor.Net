namespace ScriptTaskExecutor.Net.Models.Entities
{
    public class ScriptTask
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Statement { get; set; }
        public List<string>? Libraries { get; set; } // list of library filenames
        public ICollection<ScriptTaskVariable> ScriptTaskVariables { get; set; }
    }
}
