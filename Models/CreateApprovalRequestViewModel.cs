using System.ComponentModel.DataAnnotations;

namespace EWorkflow.Models;

// 故意跟 ApprovalRequest 分開,只放表單真的需要使用者輸入的欄位:表單只綁這個
// ViewModel,不直接綁 ApprovalRequest,這樣使用者沒辦法透過表單多塞欄位偽造
// Status/RequesterId(over-posting 攻擊)。Status/RequesterId 一律由伺服器端決定。
//
// IValidatableObject:驗證規則牽涉「兩個欄位互相比較」(結束日期不能早於
// 起始日期)時,沒辦法只靠 [Required] 這種只看單一欄位的 attribute 表達,
// 要實作這個介面、自己寫 Validate() 方法。對照 Laravel 的話,類似在
// FormRequest 裡另外加一條跨欄位規則(例如 after_or_equal:start_date),
// 只是這裡是用 C# 的介面而不是設定字串規則。
public class CreateApprovalRequestViewModel : IValidatableObject
{
    // 這裡故意不加 [Required]:LeaveType 不是 nullable(沒加 "?"),表單沒送
    // 這個欄位時,model binding 只會把它留在 CLR 預設值(Annual),不會讓
    // ModelState.IsValid 變 false。改用 [EnumDataType] 才能真正擋下無效值:
    // enum 底層就是整數,有人用瀏覽器工具把 <option value> 改成 99 這種沒
    // 定義的值一樣會 bind 成功,[EnumDataType] 會檢查這個值是不是 enum 裡
    // 真的有定義的成員(等同 Enum.IsDefined),擋掉沒定義的整數。
    [Display(Name = "假別")]
    [EnumDataType(typeof(LeaveType), ErrorMessage = "請選擇有效的假別")]
    public LeaveType LeaveType { get; set; }

    // DateOnly? 加 "?" 是 nullable:表單沒填日期時,值會是 null 而不是
    // 一個看起來「有值但其實是假的」日期(例如 0001-01-01),這樣
    // [Required] 才能正確判斷「使用者真的沒填」。
    [Required(ErrorMessage = "請選擇起始日期")]
    [Display(Name = "起始日期")]
    public DateOnly? StartDate { get; set; }

    [Required(ErrorMessage = "請選擇結束日期")]
    [Display(Name = "結束日期")]
    public DateOnly? EndDate { get; set; }

    [Required(ErrorMessage = "請輸入說明")]
    [MaxLength(4000)]
    [Display(Name = "說明")]
    public string Content { get; set; } = "";

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (StartDate != null && EndDate != null && EndDate < StartDate)
        {
            yield return new ValidationResult(
                "結束日期不能早於起始日期",
                new[] { nameof(EndDate) });
        }
    }
}
