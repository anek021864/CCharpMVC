using System;
using System.Collections.Generic;

namespace JobRequestTDM.ModelsPdeActual;

public partial class TStjigMember
{
    public string Empno { get; set; } = null!;

    public string? Salutation { get; set; }

    public string? FirstName { get; set; }

    public string? LastName { get; set; }

    public string? PositionId { get; set; }

    public string? Email { get; set; }

    public string? Cht { get; set; }

    public string? Password { get; set; }

    public string? Dep { get; set; }

    public string? Picture { get; set; }

    public string? Phonnumber { get; set; }
}
