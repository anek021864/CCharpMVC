using System;
using System.Collections.Generic;

namespace JobRequestTDM.ModelsPdeActual;

public partial class TSoftwareModel
{
    public string ModelId { get; set; } = null!;

    public DateTime? DateAdd { get; set; }

    public string? Remark { get; set; }
}
