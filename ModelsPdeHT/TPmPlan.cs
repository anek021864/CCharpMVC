using System;
using System.Collections.Generic;

namespace JobRequestTDM.ModelsPdeHT;

public partial class TPmPlan
{
    public string ModelId { get; set; } = null!;

    public string? Plan { get; set; }

    public string Rev { get; set; } = null!;

    public string JigCode { get; set; } = null!;

    public string? Frequency { get; set; }
}
