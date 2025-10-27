using System;
using System.Collections.Generic;

namespace JobRequestTDM.ModelsPdeActual;

public partial class TSoftwareMember
{
    public string? Password { get; set; }

    public string? Security { get; set; }

    public string Email { get; set; } = null!;

    public string UserName { get; set; } = null!;

    public string? DepartmentCode { get; set; }

    public string? WcCode { get; set; }

    public string? FirstName { get; set; }

    public string? LastName { get; set; }

    public string? Band { get; set; }
}
