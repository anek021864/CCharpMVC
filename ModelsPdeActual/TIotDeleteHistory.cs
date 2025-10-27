using System;
using System.Collections.Generic;

namespace JobRequestTDM.ModelsPdeActual;

public partial class TIotDeleteHistory
{
    public string Id { get; set; } = null!;

    public string? StartTime { get; set; }

    public string? EndTime { get; set; }

    public string? TactTime { get; set; }

    public string? RowsDelete1y { get; set; }

    public string? Status { get; set; }

    public string? RowsDelete10y { get; set; }
}
