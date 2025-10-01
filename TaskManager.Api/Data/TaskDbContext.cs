using Microsoft.EntityFrameworkCore;
using TaskManager.Api.Models;

namespace TaskManager.Api.Data
{
    public class TaskDbContext : DbContext
    {
        public TaskDbContext(DbContextOptions<TaskDbContext> options) : base(options) { }

        public DbSet<TaskItem> Tasks => Set<TaskItem>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Seed de ejemplo
            modelBuilder.Entity<TaskItem>().HasData(
                new TaskItem { Id = 1, Title = "Estudiar .NET", IsCompleted = false },
                new TaskItem { Id = 2, Title = "Hacer ejercicio", IsCompleted = true }
            );
        }
    }
}
