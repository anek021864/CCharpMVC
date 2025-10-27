using System;
using System.Collections.Generic;

namespace JobRequestTDM.ModelsPdeHT;

public partial class TStjigTopic
{
    public string Tid { get; set; } = null!;

    public string? Topic { get; set; }

    public string? Description1 { get; set; }

    public string? Usertopic { get; set; }

    public string? Recorddate { get; set; }

    public decimal? Viewcount { get; set; }

    public decimal? Replycount { get; set; }

    public string? Document { get; set; }

    public string? Description { get; set; }
}
