using Microsoft.EntityFrameworkCore;
using TaskTracker.Api.Entities;

namespace TaskTracker.Api.Context;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<AppTask> AppTasks { get; set; }
    public DbSet<Category> Categories { get; set; }
    
    public DbSet<AppUser> AppUsers { get; set; }
}