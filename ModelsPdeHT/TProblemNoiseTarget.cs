using System;
using System.Collections.Generic;

namespace JobRequestTDM.ModelsPdeHT;

public partial class TProblemNoiseTarget
{
    public string Year { get; set; } = null!;

    public string Months { get; set; } = null!;

    public string? Target { get; set; }

    public string Business { get; set; } = null!;
}
