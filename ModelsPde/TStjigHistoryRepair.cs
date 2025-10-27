using System;
using System.Collections.Generic;

namespace JobRequestTDM.ModelsPde;

public partial class TStjigHistoryRepair
{
    public string StockId { get; set; } = null!;

    public string DateRepair { get; set; } = null!;

    public string? RepairBy { get; set; }

    public string? Trouble { get; set; }

    public string? Case { get; set; }

    public string? Action { get; set; }

    public string? Img { get; set; }

    public string? Pdf { get; set; }

    public string? Worktime { get; set; }

    public string? Cooperated { get; set; }

    public string? Schedule { get; set; }

    public string? CategoryId { get; set; }
}
