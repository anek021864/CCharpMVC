using System;
using System.Collections.Generic;

namespace JobRequestTDM.ModelsPdeHT;

public partial class TStjigSupplier
{
    public string SupId { get; set; } = null!;

    public string? SupName { get; set; }

    public string? Country { get; set; }

    public string? SupNameSub { get; set; }

    public string? Use { get; set; }
}
