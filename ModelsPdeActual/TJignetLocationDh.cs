using System;
using System.Collections.Generic;

namespace JobRequestTDM.ModelsPdeActual;

public partial class TJignetLocationDh
{
    public string Wiressno { get; set; } = null!;

    public string? Barcode { get; set; }

    public string? Fixasset { get; set; }

    public string? DateContact { get; set; }

    public string? DateActutor { get; set; }

    public string? UpdateBy { get; set; }
}
