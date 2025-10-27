using System;
using System.Collections.Generic;

namespace JobRequestTDM.ModelsPde;

public partial class DocumentTrainingAttach
{
    public string JigCode { get; set; } = null!;

    public string DocCategoryId { get; set; } = null!;

    public string Revise { get; set; } = null!;

    public string? FileName { get; set; }
}
