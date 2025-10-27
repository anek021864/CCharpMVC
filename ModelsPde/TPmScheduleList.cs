using System;
using System.Collections.Generic;

namespace JobRequestTDM.ModelsPde;

public partial class TPmScheduleList
{
    public string ScheduleId { get; set; } = null!;

    public string JigCode { get; set; } = null!;

    public string? UsePlace { get; set; }
}
