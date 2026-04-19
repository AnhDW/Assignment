using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiPro;

public partial class ProLaodongHeso
{
    public long Id { get; set; }

    public DateOnly? NgaySanXuat { get; set; }

    public long? ProChuyenId { get; set; }

    public Guid? Laodong { get; set; }

    public double? Heso { get; set; }

    public string? Urlhinh { get; set; }

    public string? Sothe { get; set; }

    public string? Hoten { get; set; }

    public bool? IsXacNhan { get; set; }

    public bool? IsUnlock { get; set; }

    public string? MaHang { get; set; }
}
