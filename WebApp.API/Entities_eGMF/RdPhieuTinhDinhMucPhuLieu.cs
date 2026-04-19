using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class RdPhieuTinhDinhMucPhuLieu
{
    public long PhieuId { get; set; }

    public long? Dhid { get; set; }

    public string? KhachHang { get; set; }

    public string? MaHang { get; set; }

    public string? NguoiTao { get; set; }

    public DateTime? NgayTao { get; set; }

    public string? TinhTrang { get; set; }

    public DateTime? NgayBanHanh { get; set; }

    public string? NguoiBanHanh { get; set; }

    public virtual ICollection<RdBangTinhDinhMucPhuLieuChiTiet> RdBangTinhDinhMucPhuLieuChiTiets { get; set; } = new List<RdBangTinhDinhMucPhuLieuChiTiet>();
}
