using System;
using System.Collections.Generic;

namespace JobRequestTDM.ModelsPde;

public partial class TKadouMcAlarm
{
    public string Ip { get; set; } = null!;

    public string? Shift { get; set; }

    public string DateAlarm { get; set; } = null!;

    public string TimeStart { get; set; } = null!;

    public string? TimeEnd { get; set; }

    public string? AddressAlarm { get; set; }

    public string DataAlarm { get; set; } = null!;
}
