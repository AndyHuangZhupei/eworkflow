using System.ComponentModel.DataAnnotations;

namespace EWorkflow.Models;

// "{ get; set; }" 叫 auto-implemented property(自動實作屬性):C# 自動幫你生出
// 一個可讀可寫的屬性,不用自己寫存值用的欄位。對照 PHP:類似 class 裡直接宣告
// public $id;,但 C# 這樣寫額外保留了「以後想在讀/寫時加邏輯」的彈性,不用改呼叫端。
public class User
{
    public int Id { get; set; }

    [Required, MaxLength(100)]
    public string Username { get; set; } = "";

    [Required]
    public string PasswordHash { get; set; } = "";

    public UserRole Role { get; set; } = UserRole.Employee;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public enum UserRole
{
    Employee,
    Approver
}
