using System;
using System.Collections.Generic;

namespace JobRequestTDM.ModelsPdeHT;

public partial class TStjigUsing
{
    public string StockId { get; set; } = null!;

    public string Times { get; set; } = null!;

    public string? StopBy { get; set; }

    public string? StopDate { get; set; }

    public string? UserCheckStopBy { get; set; }

    public string? UserCheckStopDate { get; set; }

    public string? PdeCheckStopBy { get; set; }

    public string? PdeCheckStopDate { get; set; }

    public string? PdeApproveStopBy { get; set; }

    public string? PdeApproveStopDate { get; set; }

    public string? RestartBy { get; set; }

    public string? RestartDate { get; set; }

    public string? UserCheckRestartBy { get; set; }

    public string? UserCheckRestartDate { get; set; }

    public string? PdeCheckRestartBy { get; set; }

    public string? PdeCheckRestartDate { get; set; }

    public string? PdeApproveRestartBy { get; set; }

    public string? PdeApproveRestartDate { get; set; }

    public string? StatusUsing { get; set; }

    public string? Reason { get; set; }

    public string? RejectReason { get; set; }

    public string? CompleteStopBy { get; set; }

    public string? CompleteStopDate { get; set; }

    public string? CompleteRestartBy { get; set; }

    public string? CompleteRestartDate { get; set; }
}
