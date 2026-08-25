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

// [Display(Name = "...")]:只影響「畫面上顯示的文字」,不影響存到資料庫的值
// (資料庫還是存整數,例如 Annual = 0)。Create.cshtml 的下拉選單會讀這個屬性,
// 顯示中文選項給使用者選,但程式裡判斷還是用 LeaveType.Annual 這種英文名稱。
public enum LeaveType
{
    [Display(Name = "特休")]
    Annual,
    [Display(Name = "事假")]
    Personal,
    [Display(Name = "病假")]
    Sick,
    [Display(Name = "生理假")]
    Menstrual,
    [Display(Name = "婚假")]
    Marriage,
    [Display(Name = "喪假")]
    Funeral,
    [Display(Name = "產假")]
    Maternity,
    [Display(Name = "陪產假")]
    PaternityAccompany,
    [Display(Name = "公假")]
    Official
}

public class ApprovalRequest
{
    public int Id { get; set; }

    [Required, MaxLength(4000)]
    public string Content { get; set; } = "";

    public LeaveType LeaveType { get; set; }

    // DateOnly:只存日期、沒有時間部分(對照 PHP 的話,比較接近只存
    // "Y-m-d" 而不是完整的 datetime)。請假是以「天」為單位,不需要記錄
    // 幾點幾分,用 DateOnly 比用 DateTime 更精確表達「這個欄位不含時間」。
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }

    public RequestStatus Status { get; set; } = RequestStatus.Pending;

    // 對應到 Users 表的外鍵(foreign key),記錄這筆申請是誰送出的。
    public int RequesterId { get; set; }

    // "Requester" 是 navigation property(導覽屬性):不是資料庫的真實欄位,
    // 是 EF Core 讀資料時,順便幫你把 RequesterId 對應到的那筆 User 組好放在這裡,
    // 這樣顯示「這是誰送的申請」時可以直接寫 request.Requester.Username,不用自己另外查。
    // "= null!":告訴編譯器「這裡先當作不會是 null」——因為這個屬性是 EF Core
    // 讀資料庫時才會幫你填值,不是我們自己 new 出來的,C# 看不出這個保證,只好用
    // "!" 讓編譯器放行,但我們自己要記得:沒有透過 Include() 查出來的話它會是 null。
    public User Requester { get; set; } = null!;

    // 審核相關,都是 nullable(型別後面加 "?"):申請剛送出時還沒被審過,
    // 這幾個欄位理所當然還沒有值,用 nullable 型別可以讓「還沒審核」這個狀態
    // 用 C# 本身的型別系統表達出來,而不是塞一個假的預設值去假裝有意義。
    public int? ReviewerId { get; set; }
    public User? Reviewer { get; set; }
    public DateTime? ReviewedAt { get; set; }
    public string? RejectReason { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
