using System;
using System.Collections.Generic;

namespace JobRequestTDM.ModelsPde;

public partial class TMaintenanceJpCheck
{
    public string NoFk { get; set; } = null!;

    public string? JpCheckName { get; set; }

    public string? JpCheckStatus { get; set; }

    public string? JpCheckDate { get; set; }

    public string? JpCheckTime { get; set; }
}
