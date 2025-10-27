using System;
using System.Collections.Generic;

namespace JobRequestTDM.ModelsPdeHT;

public partial class DeliveryStatus
{
    public string IdStatus { get; set; } = null!;

    public string? StatusName { get; set; }

    public string? Process { get; set; }
}
