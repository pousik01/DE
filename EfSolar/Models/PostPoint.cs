using System;
using System.Collections.Generic;

namespace EfSolar.Models;

public partial class PostPoint
{
    public int Id { get; set; }

    public double? Index { get; set; }

    public string? City { get; set; }

    public string? Street { get; set; }

    public double? Home { get; set; }

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}
