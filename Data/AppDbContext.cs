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
    public DbSet<ApprovalRequest> ApprovalRequests => Set<ApprovalRequest>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>()
            .HasIndex(u => u.Username)
            .IsUnique();

        // 宣告 ApprovalRequest.RequesterId 真的是指向 Users 的外鍵。
        // "HasOne<User>().WithMany()" 沒有指定導覽屬性(navigation property,
        // 例如 ApprovalRequest.Requester 或 User.ApprovalRequests)——我們刻意不加
        // 這兩個屬性(minimum abstraction:目前用不到),但還是要讓資料庫層級
        // 知道這是外鍵,才會擋掉「刪除一個還有申請關聯著的 User」這種操作。
        modelBuilder.Entity<ApprovalRequest>()
            .HasOne<User>()
            .WithMany()
            .HasForeignKey(r => r.RequesterId);
    }
}
