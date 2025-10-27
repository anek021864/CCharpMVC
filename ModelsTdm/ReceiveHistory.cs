using System;
using System.Collections.Generic;

namespace JobRequestTDM.ModelsTdm;

public partial class ReceiveHistory
{
    public string IssueNo { get; set; } = null!;

    public string Times { get; set; } = null!;

    public string? Receive { get; set; }

    public string? Accept { get; set; }

    public string? Reject { get; set; }

    public string? InspectionResult { get; set; }

    public string? ReceiveDate { get; set; }

    public string? ReceiveBy { get; set; }

    public string? InspectionDate { get; set; }

    public string? InspectionBy { get; set; }

    public string? AttachFile { get; set; }
}
