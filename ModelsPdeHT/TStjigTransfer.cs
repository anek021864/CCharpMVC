using System;
using System.Collections.Generic;

namespace JobRequestTDM.ModelsPdeHT;

public partial class TStjigTransfer
{
    public string StockId { get; set; } = null!;

    public string Times { get; set; } = null!;

    public string? FromRequestBy { get; set; }

    public string? FromRequestDate { get; set; }

    public string? FromCheckBy { get; set; }

    public string? FromCheckDate { get; set; }

    public string? FromApproveBy { get; set; }

    public string? FromApproveDate { get; set; }

    public string? ToCheckBy { get; set; }

    public string? ToCheckDate { get; set; }

    public string? ToApproveBy { get; set; }

    public string? ToApproveDate { get; set; }

    public string? ToReceiveBy { get; set; }

    public string? ToReceiveDate { get; set; }

    public string? StatusTransfer { get; set; }

    public string? FromDept { get; set; }

    public string? FromWc { get; set; }

    public string? ToDept { get; set; }

    public string? ToWc { get; set; }

    public string? Reason { get; set; }

    public string? ReasonCancel { get; set; }
}
