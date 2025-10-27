using System;
using System.Collections.Generic;

namespace JobRequestTDM.ModelsPde;

public partial class T1problemUser
{
    public string EmpNo { get; set; } = null!;

    public string? EmpName { get; set; }

    public string? EmpLastname { get; set; }

    public string? PositionId { get; set; }

    public string? Email { get; set; }

    public string Password { get; set; } = null!;

    public string? Status { get; set; }

    public string? Piture { get; set; }

    public string? Depts { get; set; }

    public virtual ICollection<T1problemCoversheet> T1problemCoversheets { get; set; } = new List<T1problemCoversheet>();
}
