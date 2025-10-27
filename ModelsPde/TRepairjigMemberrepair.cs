using System;
using System.Collections.Generic;

namespace JobRequestTDM.ModelsPde;

public partial class TRepairjigMemberrepair
{
    public string RepairId { get; set; } = null!;

    public string? RepairBy { get; set; }

    public string? DateRepair { get; set; }

    public string? TimeRepair { get; set; }

    public string? Cause { get; set; }

    public string? TimeRepairjig { get; set; }

    public string? DetailRepair { get; set; }

    public string? AmountRepair { get; set; }

    public string? CommentRepariJudgment { get; set; }
}
