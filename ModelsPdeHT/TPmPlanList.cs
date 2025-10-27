using System;
using System.Collections.Generic;

namespace JobRequestTDM.ModelsPdeHT;

public partial class TPmPlanList
{
    public string StockId { get; set; } = null!;

    public string ModelId { get; set; } = null!;

    public string? JigCode { get; set; }

    public string Plan { get; set; } = null!;

    public string? Rev { get; set; }
}
