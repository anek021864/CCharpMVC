using System;
using System.Collections.Generic;

namespace JobRequestTDM.ModelsPde;

public partial class TpmdailyCheckDay
{
    public string ToolCode { get; set; } = null!;

    public string BoxId { get; set; } = null!;

    public string CheckDate { get; set; } = null!;

    public string? Result { get; set; }

    public string? Remark { get; set; }
}
