using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiPro;

public partial class BaoCaoGiaTriChart
{
    public long Id { get; set; }

    public string? Name { get; set; }

    public double? Value { get; set; }

    public string? Date { get; set; }

    public int? Type { get; set; }

    public string? Color { get; set; }

    public string? Parent { get; set; }

    public DateOnly? Thang { get; set; }
}
