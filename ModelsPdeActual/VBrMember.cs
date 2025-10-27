using System;
using System.Collections.Generic;

namespace JobRequestTDM.ModelsPdeActual;

public partial class VBrMember
{
    public string MemberId { get; set; } = null!;

    public string? MemberGebder { get; set; }

    public string? MemberFirstName { get; set; }

    public string? MemberLastName { get; set; }

    public string? MemberEmail { get; set; }

    public string? MemberTell { get; set; }

    public string? MemberDeptCode { get; set; }

    public string? MemberDeptName { get; set; }

    public string? MemberBrand { get; set; }

    public string? MemberPosition { get; set; }

    public string? DeptAbbName { get; set; }

    public string? DeptCode { get; set; }
}
