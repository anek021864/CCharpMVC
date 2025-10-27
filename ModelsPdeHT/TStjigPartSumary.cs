using System;
using System.Collections.Generic;

namespace JobRequestTDM.ModelsPdeHT;

public partial class TStjigPartSumary
{
    public string SumId { get; set; } = null!;

    public string? PayWc { get; set; }

    public string? ProdId { get; set; }

    public string? Acct { get; set; }

    public string? Subledger { get; set; }

    public string? CodeName { get; set; }

    public string? TypeId { get; set; }

    public string? ExtraCode { get; set; }

    public string? Remark { get; set; }
}
