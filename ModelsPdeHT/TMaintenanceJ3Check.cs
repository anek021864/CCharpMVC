using System;
using System.Collections.Generic;

namespace JobRequestTDM.ModelsPdeHT;

public partial class TMaintenanceJ3Check
{
    public string NoFk { get; set; } = null!;

    public string? J3CheckName { get; set; }

    public string? J3CheckStatus { get; set; }

    public string? J3CheckDate { get; set; }

    public string? J3CheckTime { get; set; }
}
