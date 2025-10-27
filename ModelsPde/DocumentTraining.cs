using System;
using System.Collections.Generic;

namespace JobRequestTDM.ModelsPde;

public partial class DocumentTraining
{
    public string JigCode { get; set; } = null!;

    public string DocCategoryId { get; set; } = null!;

    public string? TrainingDate { get; set; }

    public string? TraineeName { get; set; }

    public string? TraineePosition { get; set; }

    public string? Remark { get; set; }

    public string? DeptName { get; set; }

    public string Revise { get; set; } = null!;

    public string? EmpNo { get; set; }

    public string Number { get; set; } = null!;

    public string Mode { get; set; } = null!;
}
