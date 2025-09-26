using Microsoft.EntityFrameworkCore;
using TwTodoList.EntityConfigs;
using TwTodoList.Models;

namespace TwTodoList.Contexts;

public class AppDbContex : DbContext
{
    public DbSet<Todo> Todos => Set<Todo>();
    protected override void OnConfiguring(DbContextOptionsBuilder builder)
    {
        builder.UseSqlServer("");
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.ApplyConfiguration(new TodoEntityConfig());
    }
}