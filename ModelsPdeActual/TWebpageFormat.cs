using System;
using System.Collections.Generic;

namespace JobRequestTDM.ModelsPdeActual;

public partial class TWebpageFormat
{
    public string FormatId { get; set; } = null!;

    public string? FormatName { get; set; }

    public string? FormatFile { get; set; }

    public string? UpdateDate { get; set; }

    public string? Updateby { get; set; }
}
