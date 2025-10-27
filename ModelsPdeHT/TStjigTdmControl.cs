using System;
using System.Collections.Generic;

namespace JobRequestTDM.ModelsPdeHT;

public partial class TStjigTdmControl
{
    public string TdmNo { get; set; } = null!;

    public string? Model { get; set; }

    public string? Status { get; set; }

    public string? OrderId { get; set; }

    public string? RunNumber { get; set; }
}
