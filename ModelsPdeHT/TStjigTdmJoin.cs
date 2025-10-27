using System;
using System.Collections.Generic;

namespace JobRequestTDM.ModelsPdeHT;

public partial class TStjigTdmJoin
{
    public string JoinId { get; set; } = null!;

    public string? DetailId { get; set; }

    public string? FunctionId { get; set; }

    public string? StepId { get; set; }

    public string? CateId { get; set; }
}
