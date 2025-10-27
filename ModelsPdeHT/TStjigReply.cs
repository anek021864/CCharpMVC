using System;
using System.Collections.Generic;

namespace JobRequestTDM.ModelsPdeHT;

public partial class TStjigReply
{
    public string Tid { get; set; } = null!;

    public decimal Replyno { get; set; }

    public string? Answer1 { get; set; }

    public string? Replyname { get; set; }

    public string? Replydate { get; set; }

    public string? Ip { get; set; }

    public string? Answer { get; set; }
}
