using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class FgPhieuXuatKhoPallet
{
    public long Pid { get; set; }

    public long? RoId { get; set; }

    public long? Pxkid { get; set; }

    public DateTime? NgayQuet { get; set; }

    public string? TenNguoiQuet { get; set; }

    public string? MaRo { get; set; }

    public double? TongTrongLuong { get; set; }

    public virtual FgPhieuXuatKho? Pxk { get; set; }

    public virtual LibRo? Ro { get; set; }
}
