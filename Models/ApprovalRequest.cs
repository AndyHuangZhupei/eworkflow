using System.ComponentModel.DataAnnotations;

namespace EWorkflow.Models;

// enum(列舉):把「這個欄位只能是這幾種值之一」寫死成一個型別,比用字串
// (例如 "Pending"/"pending"/"待審核")safe,打錯字或拼法不一致編譯就會擋下來。
public enum RequestStatus
{
    Pending,
    Approved,
    Rejected
}

public class ApprovalRequest
{
    public int Id { get; set; }

    [Required, MaxLength(200)]
    public string Title { get; set; } = "";

    [Required, MaxLength(4000)]
    public string Content { get; set; } = "";

    public RequestStatus Status { get; set; } = RequestStatus.Pending;

    // 對應到 Users 表的外鍵(foreign key),記錄這筆申請是誰送出的。
    public int RequesterId { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
