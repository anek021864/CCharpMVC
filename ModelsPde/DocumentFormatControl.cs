using System;
using System.Collections.Generic;

namespace JobRequestTDM.ModelsPde;

public partial class DocumentFormatControl
{
    public string CatId { get; set; } = null!;

    public string FormatNumber { get; set; } = null!;

    public string? FormatName { get; set; }

    public string? Remark { get; set; }

    public string No { get; set; } = null!;
}
