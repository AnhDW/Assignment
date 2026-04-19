using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class OmmKeHoachThangSbd
{
    public long Skid { get; set; }

    public string? TenSize { get; set; }

    public string? TenMau { get; set; }

    public string? LoaiMau { get; set; }

    public int? SoLuong { get; set; }

    public long? Khtid { get; set; }

    public long? NguoiTao { get; set; }

    public string? TenNguoiTao { get; set; }

    public DateTime? NgayTao { get; set; }

    public long? Tkid { get; set; }

    public int? TiLe { get; set; }

    public string? ThaoTacNhap { get; set; }
}
