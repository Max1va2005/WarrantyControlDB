using System;
using System.Collections.Generic;

namespace WarrantyControlDB.Models;

public partial class Replacement
{
    public int ReplacementId { get; set; }

    public int? OldComponentId { get; set; }

    public int? NewComponentId { get; set; }

    public DateOnly? ReplacementDate { get; set; }

    public string? Reason { get; set; }

    public virtual Component? NewComponent { get; set; }

    public virtual Component? OldComponent { get; set; }
}
