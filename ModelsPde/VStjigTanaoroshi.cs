using System;
using System.Collections.Generic;

namespace JobRequestTDM.ModelsPde;

public partial class VStjigTanaoroshi
{
    public string? WcInstock { get; set; }

    public string? DeptAbbName { get; set; }

    public string StockId { get; set; } = null!;

    public string? JigCode { get; set; }

    public string? JigName { get; set; }

    public string? ModelInstock { get; set; }

    public string? CellInstock { get; set; }
}
