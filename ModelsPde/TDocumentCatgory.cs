using System;
using System.Collections.Generic;

namespace JobRequestTDM.ModelsPde;

public partial class TDocumentCatgory
{
    public string CatgId { get; set; } = null!;

    public string? CatgName { get; set; }

    public string? CatgDate { get; set; }

    public string LockerId { get; set; } = null!;
}
