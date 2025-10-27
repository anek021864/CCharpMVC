using System;
using System.Collections.Generic;

namespace JobRequestTDM.ModelsTdm;

public partial class JobStatus
{
    public string IdStatus { get; set; } = null!;

    public string? StatusName { get; set; }

    public string? Process { get; set; }
}
