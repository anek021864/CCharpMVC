using System;
using System.Collections.Generic;

namespace JobRequestTDM.ModelsPdeActual;

public partial class TWebpage
{
    public string Id { get; set; } = null!;

    public string? HeadNews { get; set; }

    public string? DetailHeadNews { get; set; }

    public string? DetailNews { get; set; }

    public string? DateUpnews { get; set; }

    public string? ImageHeadNews { get; set; }

    public string? Updateby { get; set; }

    public string? CountView { get; set; }
}
