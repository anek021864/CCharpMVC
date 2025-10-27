using System;
using System.Collections.Generic;

namespace JobRequestTDM.ModelsPde;

public partial class Contact
{
    public Guid Id { get; set; }

    public string FullName { get; set; } = null!;

    public string Email { get; set; } = null!;

    public long Phone { get; set; }

    public string Address { get; set; } = null!;
}
