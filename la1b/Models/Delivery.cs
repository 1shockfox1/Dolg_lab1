using System;
using System.Collections.Generic;

namespace la1b.Models;

public partial class Delivery
{
    public int CodeDelivery { get; set; }

    public string? NameDelivery { get; set; }

    public string? NameCompany { get; set; }

    public string? Phone { get; set; }

    public string? Inn { get; set; }

    public virtual ICollection<Purchase> Purchases { get; set; } = new List<Purchase>();
}
