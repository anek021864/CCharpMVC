using System;
using System.Collections.Generic;

namespace JobRequestTDM.ModelsTdm;

public partial class IntraStatus
{
    public string StatusId { get; set; } = null!;

    public string? StatusName { get; set; }

    public string? Remark { get; set; }
}
