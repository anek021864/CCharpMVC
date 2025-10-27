using System;
using System.Collections.Generic;

namespace JobRequestTDM.ModelsPde;

public partial class TBorrowReturnAcsCatgory
{
    public string CatgoryId { get; set; } = null!;

    public string? CatgoryName { get; set; }

    public string? CatgoryControl { get; set; }

    public string? CatgoryType { get; set; }
}
