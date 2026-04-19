using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class LibNgonNguNpl
{
    public long NgonNguId { get; set; }

    public string? Item { get; set; }

    public string? NgonNgu { get; set; }

    public long? NguoiTao { get; set; }

    public string? TenNguoiTao { get; set; }

    public DateTime? Ngaytao { get; set; }

    public long? Tkid { get; set; }

    public string? NgonNguTiengAnh { get; set; }

    public long? KhidLocal { get; set; }

    public string? NhaMay { get; set; }
}
