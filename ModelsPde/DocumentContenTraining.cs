using System;
using System.Collections.Generic;

namespace JobRequestTDM.ModelsPde;

public partial class DocumentContenTraining
{
    public string JigCode { get; set; } = null!;

    public string DocCategoryId { get; set; } = null!;

    public string Revise { get; set; } = null!;

    public string? Date { get; set; }

    public string? TrainerName { get; set; }

    public string? Dept { get; set; }

    public string? Content { get; set; }

    public string? StatusId { get; set; }

    public string Mode { get; set; } = null!;

    public string? TrainerEmpNo { get; set; }
}
