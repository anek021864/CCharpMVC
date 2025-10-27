using System;
using System.Collections.Generic;

namespace JobRequestTDM.ModelsTdm;

public partial class ZLogin
{
    public string UserId { get; set; } = null!;

    public string? Password { get; set; }

    public string? Workcenter { get; set; }

    public string? Gender { get; set; }

    public string? Firstname { get; set; }

    public string? Lastname { get; set; }

    public string? Div { get; set; }

    public string? Dept { get; set; }

    public string? Brand { get; set; }

    public string? Mail { get; set; }

    public string? Picture { get; set; }
}
