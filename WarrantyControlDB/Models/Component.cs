using System;
using System.Collections.Generic;

namespace WarrantyControlDB.Models;

public partial class Component
{
    public int ComponentId { get; set; }

    public string SerialNumber { get; set; } = null!;

    public string? Name { get; set; }

    public string? Model { get; set; }

    public string? Manufacturer { get; set; }

    public DateOnly? PurchaseDate { get; set; }

    public DateOnly? InstallationDate { get; set; }

    public int WarrantyPeriodMonths { get; set; }

    public int? ClientId { get; set; }

    public virtual Client? Client { get; set; }

    public virtual ICollection<Repair> Repairs { get; set; } = new List<Repair>();

    public virtual ICollection<Replacement> ReplacementNewComponents { get; set; } = new List<Replacement>();

    public virtual ICollection<Replacement> ReplacementOldComponents { get; set; } = new List<Replacement>();
}
