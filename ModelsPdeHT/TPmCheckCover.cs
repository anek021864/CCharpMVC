using System;
using System.Collections.Generic;

namespace JobRequestTDM.ModelsPdeHT;

public partial class TPmCheckCover
{
    public string JigCode { get; set; } = null!;

    public string? PrepareBy { get; set; }

    public string? PrepareDate { get; set; }

    public string? CheckBy { get; set; }

    public string? CheckDate { get; set; }

    public string? ApproveBy { get; set; }

    public string? ApproveDate { get; set; }

    public string? Status { get; set; }

    public string? RejectComment { get; set; }

    public string Rev { get; set; } = null!;

    public string? ReqSpecSheet { get; set; }

    public string? FileAttach { get; set; }

    public string? StrandardWoringTime { get; set; }
}
