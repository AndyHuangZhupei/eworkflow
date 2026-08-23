using EWorkflow.Models;
using Microsoft.EntityFrameworkCore;

namespace EWorkflow.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    // 這裡的 "=>" 跟 LINQ 常看到的 "u => u.Username == ..." 符號一樣,但意思不同:
    // 這是「運算式主體成員(expression-bodied member)」,等於一個只有一行的 getter,
    // 跟寫 "public DbSet<User> Users { get { return Set<User>(); } }" 是同一件事,只是簡寫。
    public DbSet<User> Users => Set<User>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>()
            .HasIndex(u => u.Username)
            .IsUnique();
    }
}
