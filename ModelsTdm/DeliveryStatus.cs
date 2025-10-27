using System;
using System.Collections.Generic;

namespace JobRequestTDM.ModelsTdm;

public partial class DeliveryStatus
{
    public string IdStatus { get; set; } = null!;

    public string? StatusName { get; set; }

    public string? Process { get; set; }

    public string? Remark { get; set; }
}
