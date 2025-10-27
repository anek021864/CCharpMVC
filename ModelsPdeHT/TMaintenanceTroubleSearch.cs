using System;
using System.Collections.Generic;

namespace JobRequestTDM.ModelsPdeHT;

public partial class TMaintenanceTroubleSearch
{
    public string TroubleForSearchNo { get; set; } = null!;

    public string? TroubleForSearchName { get; set; }

    public string? TroubleForSearchSearch { get; set; }

    public string? TroubleForSearchDate { get; set; }
}
