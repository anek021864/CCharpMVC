using System;
using System.Collections.Generic;

namespace JobRequestTDM.ModelsTdm;

public partial class IntraApproval
{
    public string JobNumber { get; set; } = null!;

    public string StatusId { get; set; } = null!;

    public string? ApproveId { get; set; }

    public string? ApproveDate { get; set; }

    public string? Remark { get; set; }
}
