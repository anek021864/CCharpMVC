using System;
using System.Collections.Generic;

namespace JobRequestTDM.ModelsPde;

public partial class TLifetimeControl
{
    public string StockId { get; set; } = null!;

    public string? Model { get; set; }

    public string WifiNumber { get; set; } = null!;

    public string? Datestart { get; set; }

    public string? Lifetime { get; set; }

    public string? RemainWarning { get; set; }

    public string? InputBy { get; set; }

    public string? Datereset { get; set; }

    public string? ResetBy { get; set; }
}
