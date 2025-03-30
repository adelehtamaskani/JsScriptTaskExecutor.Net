using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ScriptTaskExecutor.Net.Models.Entities;

namespace ScriptTaskExecutor.Net.Contexts.configs
{
    public class ScriptTaskVariableConfig : IEntityTypeConfiguration<ScriptTaskVariable>
    {
        public void Configure(EntityTypeBuilder<ScriptTaskVariable> builder)
        {
            builder.Property(x => x.Name).HasMaxLength(256);
            builder.Property(x => x.DefaultValue).HasMaxLength(2024);
            builder.Property(x=> x.Input).HasDefaultValue(false);
            builder.Property(x=> x.Output).HasDefaultValue(false);
        }
    }
}
