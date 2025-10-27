using System;
using System.Collections.Generic;

namespace JobRequestTDM.ModelsPdeActual;

public partial class TBorrowReturnAcsCatgory
{
    public string CatgoryId { get; set; } = null!;

    public string? CatgoryName { get; set; }

    public string? CatgoryControl { get; set; }

    public string? CatgoryType { get; set; }
}
