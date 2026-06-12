using System;
using System.Collections.Generic;

namespace EfSolar.Models;

public partial class Order
{
    public int Id { get; set; }

    public int? IdOrder { get; set; }

    public DateTime? DateOrder { get; set; }

    public DateTime? DateDestination { get; set; }

    public int? PostPoint { get; set; }

    public string? Surname { get; set; }

    public string? Name { get; set; }

    public string? Patronomyc { get; set; }

    public double? Code { get; set; }

    public string? Status { get; set; }

    public virtual Order1? IdOrderNavigation { get; set; }

    public virtual PostPoint? PostPointNavigation { get; set; }
}
