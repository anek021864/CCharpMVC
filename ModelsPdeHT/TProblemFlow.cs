using System;
using System.Collections.Generic;

namespace JobRequestTDM.ModelsPdeHT;

public partial class TProblemFlow
{
    public string? FRev { get; set; }

    public string FStep { get; set; } = null!;

    public string? FBrand { get; set; }

    public string? FCreateDate { get; set; }

    public string? FStepName { get; set; }

    public string? FFirstFinal { get; set; }
}
