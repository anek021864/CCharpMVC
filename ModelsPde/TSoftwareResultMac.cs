using System;
using System.Collections.Generic;

namespace JobRequestTDM.ModelsPde;

public partial class TSoftwareResultMac
{
    public string ComputerName { get; set; } = null!;

    public string? TypeMac { get; set; }

    public string? ModelMac { get; set; }

    public string? Result { get; set; }

    public string? UpdateDate { get; set; }
}
