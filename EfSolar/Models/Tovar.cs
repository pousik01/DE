using System;
using System.Collections.Generic;

namespace EfSolar.Models;

public partial class Tovar
{
    public string Артикул { get; set; } = null!;

    public string? НаименованиеТовара { get; set; }

    public string? ЕдиницаИзмерения { get; set; }

    public double? Цена { get; set; }

    public string? Поставщик { get; set; }

    public string? Производитель { get; set; }

    public string? КатегорияТовара { get; set; }

    public double? ДействующаяСкидка { get; set; }

    public double? КолВоНаСкладе { get; set; }

    public string? ОписаниеТовара { get; set; }

    public string? Фото { get; set; }

    public virtual ICollection<Order1> Order1s { get; set; } = new List<Order1>();
}
