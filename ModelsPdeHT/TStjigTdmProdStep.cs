using System;
using System.Collections.Generic;

namespace JobRequestTDM.ModelsPdeHT;

public partial class TStjigTdmProdStep
{
    public string StepId { get; set; } = null!;

    public string? StepName { get; set; }

    public string? FunctionId { get; set; }
}
