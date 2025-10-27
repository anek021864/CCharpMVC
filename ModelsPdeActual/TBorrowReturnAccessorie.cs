using System;
using System.Collections.Generic;

namespace JobRequestTDM.ModelsPdeActual;

public partial class TBorrowReturnAccessorie
{
    public string AccessorieItasset { get; set; } = null!;

    public string? AccessorieCatgoryId { get; set; }

    public string? AccessorieName { get; set; }

    public string? AccessorieStatus { get; set; }

    public string? AccessoriePicture { get; set; }

    public string? AccessorieRemark { get; set; }

    public string? AccessorieDailyCheck { get; set; }
}
