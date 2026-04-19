using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class WhChiTietPhieuSoanHangChiTietCay
{
    public string MaCay { get; set; } = null!;

    public long ChiTietPhieuSoanHangId { get; set; }

    public double? SoLuong { get; set; }

    public bool? IsXacNhan { get; set; }

    public DateTime? ThoiGianXacNhan { get; set; }

    public double? SoLuongThucNhan { get; set; }

    public long? Tkid { get; set; }

    public long? NguoiXacNhan { get; set; }

    public string? TenNguoiXacNhan { get; set; }

    public DateTime? ThoiGianQuetXuat { get; set; }

    public string? TenNguoiQuetXuat { get; set; }

    public string? MaCayMoi { get; set; }

    public long? CayId { get; set; }

    public bool? DaIn { get; set; }

    public bool? XuLy { get; set; }

    public virtual WhChiTietPhieuSoanHang ChiTietPhieuSoanHang { get; set; } = null!;
}
