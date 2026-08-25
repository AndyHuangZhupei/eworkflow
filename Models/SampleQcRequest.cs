using System.ComponentModel.DataAnnotations;

namespace EWorkflow.Models;

public class SampleQcRequest
{
    public int Id { get; set; }

    [Required, MaxLength(200)]
    public string Title { get; set; } = "";

    public RequestStatus Status { get; set; } = RequestStatus.Pending;

    public int RequesterId { get; set; }
    public User Requester { get; set; } = null!;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // 3 個檢測項目是固定的(名稱寫死在 Views/SampleQcRequests/Create.cshtml 裡),
    // 不是使用者自訂,所以直接開 3 組欄位就好,不需要另外一張子表存「第幾項」。
    [MaxLength(200)]
    public string Item1Value { get; set; } = "";
    public bool Item1Passed { get; set; }

    [MaxLength(200)]
    public string Item2Value { get; set; } = "";
    public bool Item2Passed { get; set; }

    [MaxLength(200)]
    public string Item3Value { get; set; } = "";
    public bool Item3Passed { get; set; }
}
