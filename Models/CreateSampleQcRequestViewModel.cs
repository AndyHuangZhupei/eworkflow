using System.ComponentModel.DataAnnotations;

namespace EWorkflow.Models;

public class CreateSampleQcRequestViewModel
{
    [Display(Name = "樣本標題")]
    [Required(ErrorMessage = "請輸入樣本標題")]
    [MaxLength(200)]
    public string Title { get; set; } = "";

    [Display(Name = "檢測數值")]
    [Required(ErrorMessage = "請輸入檢測數值")]
    [MaxLength(200)]
    public string Item1Value { get; set; } = "";

    // bool?(nullable bool)而不是 bool:一般 bool 一定有預設值(false),表單一打開
    // 「不合格」那顆按鈕就會看起來像已經被選起來,容易誤導。用 bool? 讓「還沒選」
    // 有自己的狀態(null),兩顆按鈕預設都不選,逼使用者一定要自己點一個才能送出。
    [Required(ErrorMessage = "請選擇合格或不合格")]
    public bool? Item1Passed { get; set; }

    [Display(Name = "檢測數值")]
    [Required(ErrorMessage = "請輸入檢測數值")]
    [MaxLength(200)]
    public string Item2Value { get; set; } = "";

    [Required(ErrorMessage = "請選擇合格或不合格")]
    public bool? Item2Passed { get; set; }

    [Display(Name = "檢測數值")]
    [Required(ErrorMessage = "請輸入檢測數值")]
    [MaxLength(200)]
    public string Item3Value { get; set; } = "";

    [Required(ErrorMessage = "請選擇合格或不合格")]
    public bool? Item3Passed { get; set; }

    // 3 個項目各自的合格/不合格是個別檢測結果,「最終判定」是另外獨立的一個決定——
    // 整張單最後算合格還是不合格,直接看這個欄位,不是自動拿 3 項做 AND 運算出來的。
    // 這樣才符合實際情況:即使 3 項各自都過,最終要不要放行還是要由人明確做一次判斷、
    // 蓋下這個章。
    [Display(Name = "最終判定")]
    [Required(ErrorMessage = "請選擇最終判定")]
    public bool? FinalPassed { get; set; }
}
