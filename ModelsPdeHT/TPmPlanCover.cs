using System;
using System.Collections.Generic;

namespace JobRequestTDM.ModelsPdeHT;

public partial class TPmPlanCover
{
    public string StockId { get; set; } = null!;

    public string Rev { get; set; } = null!;

    public string? PrepareBy { get; set; }

    public string? PrepareDate { get; set; }

    public string? CheckBy { get; set; }

    public string? CheckDate { get; set; }

    public string? ApproveBy { get; set; }

    public string? ApproveDate { get; set; }

    public string? Status { get; set; }

    public string? PlanStart { get; set; }

    public string? Frequency { get; set; }

    public string? Remark { get; set; }
}
