using System;
using System.Collections.Generic;

namespace JobRequestTDM.ModelsPdeActual;

public partial class TBorrowReturnDailyCover
{
    public string Month { get; set; } = null!;

    public string? Place { get; set; }

    public string? Wc { get; set; }

    public string? Remark { get; set; }

    public string? PrepareBy { get; set; }

    public string? PrepareDate { get; set; }

    public string? CheckBy { get; set; }

    public string? CheckDate { get; set; }

    public string? ApproveBy { get; set; }

    public string? ApproveDate { get; set; }

    public string? Status { get; set; }

    public string Year { get; set; } = null!;
}
