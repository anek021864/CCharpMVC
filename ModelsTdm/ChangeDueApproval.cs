using System;
using System.Collections.Generic;

namespace JobRequestTDM.ModelsTdm;

public partial class ChangeDueApproval
{
    public string Times { get; set; } = null!;

    public string JobNumber { get; set; } = null!;

    public string? UserId { get; set; }

    public string? ApproveDate { get; set; }

    public string? Remark { get; set; }

    public string StatusId { get; set; } = null!;
}
