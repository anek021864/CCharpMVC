using System;
using System.Collections.Generic;

namespace JobRequestTDM.ModelsPde;

public partial class TpmdailyCheckApproval
{
    public string ToolCode { get; set; } = null!;

    public string FlowId { get; set; } = null!;

    public DateTime? ApproveDate { get; set; }

    public string? ApproveBy { get; set; }

    public string CheckDate { get; set; } = null!;

    public string BoxId { get; set; } = null!;
}
