using System;
using System.Collections.Generic;

namespace JobRequestTDM.ModelsPde;

public partial class TProblemFlowShort
{
    public string FRev { get; set; } = null!;

    public string FStep { get; set; } = null!;

    public string? FBrand { get; set; }

    public string? FCreateDate { get; set; }

    public string? FStepName { get; set; }

    public string? FFirstFinal { get; set; }
}
