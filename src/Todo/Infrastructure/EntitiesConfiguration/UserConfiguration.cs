using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Todo.Domain.User;

namespace Todo.Infrastructure.EntitiesConfiguration;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(item => item.Username).HasMaxLength(255).HasColumnType("VARCHAR(255)");

        builder.Property(item => item.Email).HasMaxLength(511).HasColumnType("VARCHAR(511)");

        builder.HasIndex(item => item.Username).IsUnique();
        builder.HasIndex(item => item.Email).IsUnique();

        builder.HasMany<Todo.Domain.Todo.Todo>()
            .WithOne()
            .HasPrincipalKey(i => i.Id)
            .HasForeignKey(i => i.UserId);
    }
}