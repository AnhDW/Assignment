using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class WhPhieuChuyenKhoFobChiTietCay
{
    public string? MaCay { get; set; }

    public long? ChiTietPhieuChuyenId { get; set; }

    public double? SoLuong { get; set; }

    public long? CayId { get; set; }

    public string? MaCayMoi { get; set; }
}
