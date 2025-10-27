using System;
using System.Collections.Generic;

namespace JobRequestTDM.ModelsPde;

public partial class TKadouMcHoliday
{
    public string Year { get; set; } = null!;

    public string Month { get; set; } = null!;

    public string? Holiday { get; set; }
}
