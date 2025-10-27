using System;
using System.Collections.Generic;

namespace JobRequestTDM.Models;

public partial class UrgentJobStatus
{
    public string IdStatus { get; set; } = null!;

    public string? StatusName { get; set; }

    public string? Process { get; set; }
}
