using System;
using System.Collections.Generic;

namespace JobRequestTDM.ModelsPdeActual;

public partial class ProtectUsb
{
    public string UsbNumber { get; set; } = null!;

    public DateTime? UsbDate { get; set; }

    public string? UsbTime { get; set; }

    public decimal? Status { get; set; }
}
