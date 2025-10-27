using System;
using System.Collections.Generic;

namespace JobRequestTDM.ModelsPde;

public partial class Tpmmaster
{
    public string ToolCode { get; set; } = null!;

    public string? ToolName { get; set; }

    public string? Maker { get; set; }

    public string? Photo { get; set; }
}
