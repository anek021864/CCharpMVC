using System;
using System.Collections.Generic;

namespace JobRequestTDM.ModelsPdeHT;

public partial class TMaintenanceM1Present
{
    public string NoFk { get; set; } = null!;

    public string? MPresentName { get; set; }

    public string? MPresentStatus { get; set; }

    public string? MPresentDate { get; set; }

    public string? MPresentTime { get; set; }

    public string? MPresentComment { get; set; }
}
