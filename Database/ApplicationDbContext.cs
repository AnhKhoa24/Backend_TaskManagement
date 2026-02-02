using Microsoft.EntityFrameworkCore;
using Models;


namespace Database;

public sealed class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
: DbContext(options)
{
   public DbSet<TodoTask> TodoTasks {get; set;}
   protected override void OnModelCreating(ModelBuilder modelBuilder)
   {
      modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
   }
}


