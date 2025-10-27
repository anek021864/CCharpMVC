using System;
using System.Collections.Generic;

namespace JobRequestTDM.ModelsPde;

public partial class TStjigHistoryTranfer
{
    public string TranferDate { get; set; } = null!;

    public string StockId { get; set; } = null!;

    public string? WcCode { get; set; }

    public string? DeptCode { get; set; }

    public string? Remark { get; set; }

    public string? TranferBy { get; set; }

    public string? ReceiveTranferBy { get; set; }

    public string? WcOld { get; set; }

    public string? DeptOld { get; set; }

    public string? ReceiveTranferDate { get; set; }
}
