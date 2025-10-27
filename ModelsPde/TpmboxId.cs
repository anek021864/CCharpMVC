using System;
using System.Collections.Generic;

namespace JobRequestTDM.ModelsPde;

public partial class TpmboxId
{
    public string BoxId { get; set; } = null!;

    public string ToolCode { get; set; } = null!;

    public short? Qty { get; set; }

    public string? BoxName { get; set; }
}
