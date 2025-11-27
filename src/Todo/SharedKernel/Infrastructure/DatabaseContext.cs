using System.Reflection;
using Microsoft.EntityFrameworkCore;
using Todo.Domain.User;

namespace Todo.SharedKernel.Infrastructure;

public class DatabaseContext(DbContextOptions<DatabaseContext> options) : DbContext(options)
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
    }
    public DbSet<User> Users { get; set; }
    
    public DbSet<Todo.Domain.Todo.Todo> Todos { get; set; }
}