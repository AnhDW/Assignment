using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class OmmDonHangPhienBanDinhMuc
{
    public long Dmcid { get; set; }

    public long? Dhid { get; set; }

    public int? SoPhienBan { get; set; }

    public bool? IsActive { get; set; }

    public string? GhiChu { get; set; }

    public long? NguoiTao { get; set; }

    public string? TenNguoiTao { get; set; }

    public DateTime? NgayTao { get; set; }

    public long? Tkid { get; set; }

    public virtual OmmDonHang? Dh { get; set; }

    public virtual ICollection<OmmDonHangDinhMucChuanChiTiet> OmmDonHangDinhMucChuanChiTiets { get; set; } = new List<OmmDonHangDinhMucChuanChiTiet>();
}
