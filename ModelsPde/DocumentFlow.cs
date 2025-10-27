using System;
using System.Collections.Generic;

namespace JobRequestTDM.ModelsPde;

public partial class DocumentFlow
{
    public string FlowId { get; set; } = null!;

    public string CategoryId { get; set; } = null!;

    public string FlowRev { get; set; } = null!;

    public string? FlowName { get; set; }

    public string? Brand { get; set; }
}
