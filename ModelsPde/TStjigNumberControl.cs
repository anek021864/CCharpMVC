using System;
using System.Collections.Generic;

namespace JobRequestTDM.ModelsPde;

public partial class TStjigNumberControl
{
    public string? Position1 { get; set; }

    public string? Position2 { get; set; }

    public string? Position3 { get; set; }

    public string? RunNumber { get; set; }

    public string ControlNumber { get; set; } = null!;

    public string? JigCode { get; set; }

    public string Model { get; set; } = null!;
}
