using System;
using System.Collections.Generic;

namespace JobRequestTDM.ModelsPdeHT;

public partial class TPmCriterion
{
    public string CriteriaId { get; set; } = null!;

    public string? CriteriaName { get; set; }

    public string? CriteriaSpec { get; set; }

    public string? CriteriaMethod { get; set; }

    public string? CriteriaType { get; set; }

    public string? ContentId { get; set; }

    public string? CriteriaPic { get; set; }
}
