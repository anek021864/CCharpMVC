using System;
using System.Collections.Generic;

namespace JobRequestTDM.ModelsPdeHT;

public partial class TProblemApproval
{
    public string PId { get; set; } = null!;

    public string FRev { get; set; } = null!;

    public string FStep { get; set; } = null!;

    public string? ApproverId { get; set; }

    public string? ApproverDate { get; set; }
}
