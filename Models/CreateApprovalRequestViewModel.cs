using System.ComponentModel.DataAnnotations;

namespace EWorkflow.Models;

// 故意跟 ApprovalRequest 分開、只放 Title/Content:表單只綁這個 ViewModel,
// 不直接綁 ApprovalRequest,這樣使用者沒辦法透過表單多塞欄位偽造
// Status/RequesterId(over-posting 攻擊)。Status/RequesterId 一律由伺服器端決定。
public class CreateApprovalRequestViewModel
{
    [Required(ErrorMessage = "請輸入標題")]
    [MaxLength(200)]
    public string Title { get; set; } = "";

    [Required(ErrorMessage = "請輸入內容")]
    [MaxLength(4000)]
    public string Content { get; set; } = "";
}
