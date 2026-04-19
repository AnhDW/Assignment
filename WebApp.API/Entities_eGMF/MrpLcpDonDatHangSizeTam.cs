using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class MrpLcpDonDatHangSizeTam
{
    public string IdTam { get; set; } = null!;

    public string? TenSize { get; set; }

    public string? TenMau { get; set; }

    public string? LoaiMau { get; set; }

    public int? SoLuong { get; set; }

    public long? Polcpid { get; set; }

    public long? NguoiTao { get; set; }

    public string? TenNguoiTao { get; set; }

    public DateTime? NgayTao { get; set; }

    public long? Tkid { get; set; }

    public int? LanDat { get; set; }
}
