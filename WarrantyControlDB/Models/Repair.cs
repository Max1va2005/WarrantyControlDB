using System;
using System.Collections.Generic;

namespace WarrantyControlDB.Models;

public partial class Repair
{
    public int RepairId { get; set; }

    public int? ComponentId { get; set; }

    public DateOnly? RepairDate { get; set; }

    public string? ProblemDescription { get; set; }

    public string? RepairDetails { get; set; }

    public string? RepairedBy { get; set; }

    public bool IsUnderWarranty { get; set; }

    public virtual Component? Component { get; set; }
}
