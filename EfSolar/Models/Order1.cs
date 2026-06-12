using System;
using System.Collections.Generic;

namespace EfSolar.Models;

public partial class Order1
{
    public int Id { get; set; }

    public string? Article { get; set; }

    public double? Quantity { get; set; }

    public virtual Tovar? ArticleNavigation { get; set; }

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}
