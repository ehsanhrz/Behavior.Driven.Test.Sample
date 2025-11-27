using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Todo.Infrastructure.EntitiesConfiguration;

public class TodoConfiguration : IEntityTypeConfiguration<Domain.Todo.Todo>
{
    public void Configure(EntityTypeBuilder<Domain.Todo.Todo> builder)
    {
        builder.HasKey(x => x.Id);
        
        builder.Property(item => item.Title).HasMaxLength(255).HasColumnType("VARCHAR(255)");

        builder.Property(item => item.Description).HasMaxLength(511).HasColumnType("VARCHAR(511)");
        
        builder.HasIndex(item => item.Title).IsUnique();
    }
}