using System;
using System.Collections.Generic;

namespace JobRequestTDM.ModelsPdeHT;

public partial class VPmRecord
{
    public string CriteriaId { get; set; } = null!;

    public string? CheckName { get; set; }

    public string? ContentName { get; set; }

    public string? CriteriaName { get; set; }

    public string? CriteriaSpec { get; set; }

    public string? CriteriaMethod { get; set; }
}
