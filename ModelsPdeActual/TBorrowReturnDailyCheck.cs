using System;
using System.Collections.Generic;

namespace JobRequestTDM.ModelsPdeActual;

public partial class TBorrowReturnDailyCheck
{
    public string DailyId { get; set; } = null!;

    public string ItAsset { get; set; } = null!;

    public string? Result { get; set; }

    public string? CheckYear { get; set; }

    public string? CheckMonth { get; set; }

    public string? CheckDay { get; set; }

    public string? Remark { get; set; }

    public string? CheckDate { get; set; }

    public string? CheckBy { get; set; }
}
