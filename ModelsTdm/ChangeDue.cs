using System;
using System.Collections.Generic;

namespace JobRequestTDM.ModelsTdm;

public partial class ChangeDue
{
    public string JobNumber { get; set; } = null!;

    public string Times { get; set; } = null!;

    public string? CurrentStatusJob { get; set; }

    public string? DueOld { get; set; }

    public string? DueNew { get; set; }

    public string? CurrentStatusId { get; set; }

    public string? Reason { get; set; }
}
