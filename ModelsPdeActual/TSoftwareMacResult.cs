using System;
using System.Collections.Generic;

namespace JobRequestTDM.ModelsPdeActual;

public partial class TSoftwareMacResult
{
    public string TypeMac { get; set; } = null!;

    public string ModelMac { get; set; } = null!;

    public string IdMac { get; set; } = null!;

    public string PcName { get; set; } = null!;

    public string? Result { get; set; }

    public string? DateUpdate { get; set; }
}
