using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class WhPhieuNhapKhoNplChiTietCay
{
    public string? MaCay { get; set; }

    public long? ChiTietPhieuNhapId { get; set; }

    public double? SoLuong { get; set; }

    public long? CayId { get; set; }

    public string? MaCayMoi { get; set; }

    public double? SoLuongXuat { get; set; }
}
