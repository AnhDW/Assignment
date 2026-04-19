using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class LibDsloiKiemVai
{
    public long Lid { get; set; }

    public string? MaLoi { get; set; }

    public string? TenLoi { get; set; }

    public long? NguoiTao { get; set; }

    public string? TenNguoiTao { get; set; }

    public DateTime? NgayTao { get; set; }

    public long? Tkid { get; set; }

    public long? Nid { get; set; }

    public int? Diem { get; set; }

    public bool? IsSoYard { get; set; }

    public virtual LibDsloiNhomKiemVai? NidNavigation { get; set; }

    public virtual ICollection<QmPhieuKiemVaiCayChiTiet> QmPhieuKiemVaiCayChiTiets { get; set; } = new List<QmPhieuKiemVaiCayChiTiet>();
}
