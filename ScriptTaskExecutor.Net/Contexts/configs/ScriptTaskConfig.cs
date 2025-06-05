using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ScriptTaskExecutor.Net.Models.Entities;
using System.Text.Json;

namespace ScriptTaskExecutor.Net.Contexts.configs
{
    public class ScriptTaskConfig : IEntityTypeConfiguration<ScriptTask>
    {
        public void Configure(EntityTypeBuilder<ScriptTask> builder)
        {
            builder.Property(x=> x.Name).HasMaxLength(256);
            builder.Property(x => x.Libraries).HasConversion(
                v=> v == null ? null : JsonSerializer.Serialize(v, (JsonSerializerOptions?)null),
                v=> string.IsNullOrEmpty(v) ? new List<string>() : JsonSerializer.Deserialize<List<string>>(v, (JsonSerializerOptions?)null) ?? new List<string>()
                );
        }
    }
}
