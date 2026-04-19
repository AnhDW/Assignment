using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class QmPhieuKiemVaiCayChiTiet
{
    public long Ctlid { get; set; }

    public string? MaLoi { get; set; }

    public string? TenLoi { get; set; }

    public int? SoDiem { get; set; }

    public double? SoYard { get; set; }

    public double? DiemTrungBinh { get; set; }

    public int? ViTri { get; set; }

    public string? TenNguoiTao { get; set; }

    public DateTime? NgayTao { get; set; }

    public long? NguoiTao { get; set; }

    public long? Tkid { get; set; }

    public long? Ctid { get; set; }

    public long? Lid { get; set; }

    public string? ViTriKiem { get; set; }

    public int? TuViTri { get; set; }

    public int? DenViTri { get; set; }

    public int? SoLoi { get; set; }

    public double? TongDiem { get; set; }

    public long? CtlidLocal { get; set; }

    public string? NhaMay { get; set; }

    public virtual QmPhieuKiemVaiCayVai? Ct { get; set; }

    public virtual LibDsloiKiemVai? LidNavigation { get; set; }
}
