using System;
using System.Collections.Generic;

namespace JobRequestTDM.ModelsPde;

public partial class TStjigModel
{
    public string Model { get; set; } = null!;

    public string Bg { get; set; } = null!;

    public string? Amount { get; set; }

    public string? Wc { get; set; }

    public string? Dateadd { get; set; }

    public string? ProductCat { get; set; }
}
