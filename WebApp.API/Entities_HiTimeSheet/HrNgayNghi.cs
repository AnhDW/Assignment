using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiTimeSheet;

public partial class HrNgayNghi
{
    public int Id { get; set; }

    public string? TenNgayNghi { get; set; }

    public DateTime? NgayThang { get; set; }

    public double? HeSo { get; set; }

    public bool? NgayLe { get; set; }

    public bool? NgayNghiPhepTapTrung { get; set; }

    public bool? NgayNghiBu { get; set; }
}
