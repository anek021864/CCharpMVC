using System;
using System.Collections.Generic;

namespace JobRequestTDM.ModelsPdeHT;

public partial class TPmRecordReport
{
    public string StockId { get; set; } = null!;

    public string? AbDefPoin { get; set; }

    public string? Solution { get; set; }

    public string? TreatentDate { get; set; }

    public string? FollowDate { get; set; }

    public string? PersonBy { get; set; }

    public string? PersonDate { get; set; }

    public string? ApproveBy { get; set; }

    public string? ApproveDate { get; set; }

    public string Times { get; set; } = null!;

    public string? RecordStatus { get; set; }

    public string? JigCode { get; set; }

    public string? CheckBy { get; set; }

    public string? CheckDate { get; set; }

    public string? Fixasset { get; set; }

    public string? WorkingTime { get; set; }

    public string? AttachFile { get; set; }

    public string? CheckSheetRev { get; set; }
}
