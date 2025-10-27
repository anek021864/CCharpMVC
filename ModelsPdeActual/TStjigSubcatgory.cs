using System;
using System.Collections.Generic;

namespace JobRequestTDM.ModelsPdeActual;

public partial class TStjigSubcatgory
{
    public string SubId { get; set; } = null!;

    public string CatId { get; set; } = null!;

    public string? JigName { get; set; }

    public string? JigCode { get; set; }
}
