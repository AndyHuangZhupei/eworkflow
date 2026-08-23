using System.ComponentModel.DataAnnotations;

namespace EWorkflow.Models;

public class RejectApprovalRequestViewModel
{
    public int RequestId { get; set; }

    [Required(ErrorMessage = "請填寫駁回理由")]
    [MaxLength(1000)]
    public string Reason { get; set; } = "";
}
