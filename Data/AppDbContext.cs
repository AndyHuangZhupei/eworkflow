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
    public DbSet<SampleQcRequest> SampleQcRequests => Set<SampleQcRequest>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>()
            .HasIndex(u => u.Username)
            .IsUnique();

        // 宣告 ApprovalRequest.RequesterId 真的是指向 Users 的外鍵,並且對應到
        // Requester 這個 navigation property(現在待審核清單要顯示「誰送的」,用得到)。
        // .OnDelete(DeleteBehavior.Restrict):不用 EF Core 預設的 Cascade——
        // 不希望「刪除一個 User」這個以後才會有的功能,連帶把他所有申請紀錄都刪掉。
        modelBuilder.Entity<ApprovalRequest>()
            .HasOne(r => r.Requester)
            .WithMany()
            .HasForeignKey(r => r.RequesterId)
            .OnDelete(DeleteBehavior.Restrict);

        // Reviewer 是 nullable(申請可能還沒被審過),EF Core 對 nullable 外鍵
        // 預設就不會 cascade,所以這裡不用特別再設 OnDelete。
        modelBuilder.Entity<ApprovalRequest>()
            .HasOne(r => r.Reviewer)
            .WithMany()
            .HasForeignKey(r => r.ReviewerId);

        modelBuilder.Entity<SampleQcRequest>()
            .HasOne(r => r.Requester)
            .WithMany()
            .HasForeignKey(r => r.RequesterId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
