using System;
using System.Collections.Generic;

namespace JobRequestTDM.ModelsPdeHT;

public partial class TStjigPartRequestCover
{
    public string IssueNumber { get; set; } = null!;

    public string? PayWc { get; set; }

    public string? ProductGroupId { get; set; }

    public string? TypeId { get; set; }

    public string? Subledger { get; set; }

    public string? SuppId { get; set; }

    public string? Purpose { get; set; }

    public string? ReceivePartId { get; set; }

    public string? PrepareBy { get; set; }

    public string? PrepareDate { get; set; }

    public string? CheckBy { get; set; }

    public string? CheckDate { get; set; }

    public string? Approve1By { get; set; }

    public string? Approve1Date { get; set; }

    public string? Approve2By { get; set; }

    public string? Approve2Date { get; set; }

    public string? Status { get; set; }

    public string? Tell { get; set; }

    public string? Distribution { get; set; }

    public string? Extra { get; set; }

    public string? Amount { get; set; }

    public string? Model { get; set; }

    public string? NeedDate { get; set; }

    public string? RejectComment { get; set; }

    public string? DownloadStatus { get; set; }

    public string? DownloadDate { get; set; }
}
