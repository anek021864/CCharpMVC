using System;
using System.Collections.Generic;

namespace JobRequestTDM.ModelsPdeHT;

public partial class TPmRecordRevcheck
{
    public string StockId { get; set; } = null!;

    public string Times { get; set; } = null!;

    public string? JigRevCheck1 { get; set; }

    public string? JigRevCheck2 { get; set; }

    public string? DateCheck1 { get; set; }

    public string? DateCheck2 { get; set; }

    public string? PrepareBy { get; set; }

    public string? PrepareDate { get; set; }

    public string? CheckBy { get; set; }

    public string? CheckDate { get; set; }

    public string? ApproveBy { get; set; }

    public string? ApproveDate { get; set; }

    public string? Status { get; set; }

    public string? ReportFile { get; set; }

    public string? ReasonAb { get; set; }
}
