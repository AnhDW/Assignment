using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class LibRo
{
    public long Rid { get; set; }

    public string? MaRo { get; set; }

    public string? TenRo { get; set; }

    public long? Vtid { get; set; }

    public string? TenViTri { get; set; }

    public long? NguoiTao { get; set; }

    public string? TenNguoiTao { get; set; }

    public DateTime? NgayTao { get; set; }

    public long? Tkid { get; set; }

    public long? Kid { get; set; }

    public int? Stt { get; set; }

    public double? SoKg { get; set; }

    public DateTime? NgayCan { get; set; }

    public virtual ICollection<FgPhieuXuatKhoPallet> FgPhieuXuatKhoPallets { get; set; } = new List<FgPhieuXuatKhoPallet>();
}
