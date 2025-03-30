using Microsoft.EntityFrameworkCore;
using ScriptTaskExecutor.Net.Models.Entities;
using System.Reflection;

namespace ScriptTaskExecutor.Net.Contexts
{
    public class DatabaseContext: DbContext, IDatabaseContext
    {
        public DbSet<ScriptTask> ScriptTasks { get; set; }
        public DbSet<ScriptTaskVariable> ScriptTaskVariables { get; set; }

        public DatabaseContext(DbContextOptions<DatabaseContext> options) : base(options)
        {
            
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }
    }
}
