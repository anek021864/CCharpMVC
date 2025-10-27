using System;
using System.Collections.Generic;

namespace JobRequestTDM.ModelsTdm;

public partial class IntraCompany
{
    public string ControlNumber { get; set; } = null!;

    public string? CurrentStatusId { get; set; }

    public string? IssueNo { get; set; }

    public string? AccountCode { get; set; }

    public string? Subledger { get; set; }

    public string? BudgetCode { get; set; }

    public string? ChargWc { get; set; }

    public string? JobNumber { get; set; }

    public string? UserId { get; set; }

    public string? IssueDate { get; set; }

    public string? Subject { get; set; }
}
