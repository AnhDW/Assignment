using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class OmmKeHoachThangSbdVersion
{
    public long SkidVer { get; set; }

    public long? KhtidVer { get; set; }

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

    public DateTime? NgayBanHanh { get; set; }

    public string? NguoiBanHanh { get; set; }

    public virtual OmmKeHoachThangVersion? KhtidVerNavigation { get; set; }
}
