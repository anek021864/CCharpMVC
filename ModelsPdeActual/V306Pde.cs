using System;
using System.Collections.Generic;

namespace JobRequestTDM.ModelsPdeActual;

public partial class V306Pde
{
    public string WcCode { get; set; } = null!;

    public string? WcAbbName { get; set; }

    public string? DeptCode { get; set; }

    public string? DeptAbbName { get; set; }

    public string? DivCls { get; set; }

    public string? DivAbbName { get; set; }
}
