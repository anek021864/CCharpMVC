using System;
using System.Collections.Generic;

namespace JobRequestTDM.ModelsPde;

public partial class TPmSchedulePlan
{
    public string Times { get; set; } = null!;

    public string JigCode { get; set; } = null!;

    public string? Plan { get; set; }

    public string? Actual { get; set; }

    public string? Remark { get; set; }

    public string ScheduleId { get; set; } = null!;
}
