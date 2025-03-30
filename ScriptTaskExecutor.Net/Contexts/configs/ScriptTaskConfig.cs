using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ScriptTaskExecutor.Net.Models.Entities;

namespace ScriptTaskExecutor.Net.Contexts.configs
{
    public class ScriptTaskConfig : IEntityTypeConfiguration<ScriptTask>
    {
        public void Configure(EntityTypeBuilder<ScriptTask> builder)
        {
            builder.Property(x=> x.Name).HasMaxLength(256);
        }
    }
}
