using System;
using System.Collections.Generic;

namespace JobRequestTDM.ModelsPdeHT;

public partial class TMaintenanceMApprove
{
    public string NoFk { get; set; } = null!;

    public string? MApproveName { get; set; }

    public string? MApproveStatus { get; set; }

    public string? MApproveDate { get; set; }

    public string? MApproveTime { get; set; }
}
