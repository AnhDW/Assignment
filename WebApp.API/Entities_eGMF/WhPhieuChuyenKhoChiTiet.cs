using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class WhPhieuChuyenKhoChiTiet
{
    public long IdChiTiet { get; set; }

    public long? LenhId { get; set; }

    public string? MaCay { get; set; }

    public float? SoLuong { get; set; }

    public string? MaHang { get; set; }

    public string? CumPo { get; set; }

    public string? GhiChu { get; set; }

    public long? Dhid { get; set; }

    public long? CayId { get; set; }

    public virtual WhPhieuChuyenKho? Lenh { get; set; }
}
