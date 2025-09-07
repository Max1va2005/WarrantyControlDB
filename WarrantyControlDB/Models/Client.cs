using System;
using System.Collections.Generic;

namespace WarrantyControlDB.Models;

public partial class Client
{
    public int ClientId { get; set; }

    public string? Name { get; set; }

    public string? ContactInfo { get; set; }

    public virtual ICollection<Component> Components { get; set; } = new List<Component>();
}
