using System;
using System.Collections.Generic;

namespace JobRequestTDM.ModelsPdeHT;

public partial class TStjigTdmDetail
{
    public string OrderId { get; set; } = null!;

    public string? CategoryProduct { get; set; }

    public string? DetailProduct { get; set; }

    public string? MissionProduct { get; set; }

    public string? UseProduct { get; set; }
}
