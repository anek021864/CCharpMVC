using System;
using System.Collections.Generic;

namespace JobRequestTDM.ModelsPde;

public partial class TpmdailyCheckCover
{
    public string ToolCode { get; set; } = null!;

    public string CurrentFlowId { get; set; } = null!;

    public string BoxId { get; set; } = null!;

    public string TpmcateId { get; set; } = null!;
}
