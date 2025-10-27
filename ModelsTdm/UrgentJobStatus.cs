using System;
using System.Collections.Generic;

namespace JobRequestTDM.ModelsTdm;

public partial class UrgentJobStatus
{
    public string StatusId { get; set; } = null!;

    public string? StatusName { get; set; }

    public string? Process { get; set; }
}
