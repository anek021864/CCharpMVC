using System;
using System.Collections.Generic;

namespace JobRequestTDM.ModelsPde;

public partial class TStjigPartRequest
{
    public string IssueNumber { get; set; } = null!;

    public string? PartName { get; set; }

    public string PartNo { get; set; } = null!;

    public string? Dim { get; set; }

    public string? Process { get; set; }

    public string? Qty { get; set; }

    public string? UnitPrice { get; set; }

    public string? Amount { get; set; }

    public string? NeedDate { get; set; }

    public string RequestId { get; set; } = null!;

    public string? Extra { get; set; }
}
