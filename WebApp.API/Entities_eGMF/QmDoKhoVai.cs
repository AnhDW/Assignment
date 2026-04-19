using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class QmDoKhoVai
{
    public long KhoId { get; set; }

    public string? ViTri { get; set; }

    public double? KhoCm { get; set; }

    public double? KhoIn { get; set; }

    public string? TenNguoiTao { get; set; }

    public DateTime? NgayTao { get; set; }

    public long? NguoiTao { get; set; }

    public long? Tkid { get; set; }

    public long? Ctid { get; set; }

    public long? KhoIdLocal { get; set; }

    public string? NhaMay { get; set; }

    public virtual QmPhieuKiemVaiCayVai? Ct { get; set; }
}
