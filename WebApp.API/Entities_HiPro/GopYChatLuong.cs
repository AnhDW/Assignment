using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiPro;

public partial class GopYChatLuong
{
    public long Id { get; set; }

    public int? CusId { get; set; }

    public string? CusName { get; set; }

    public int? ChuyenId { get; set; }

    public string? ChuyenName { get; set; }

    public string? MaHang { get; set; }

    public string? Po { get; set; }

    public int? PoId { get; set; }

    public string? Color { get; set; }

    public string? Size { get; set; }

    public bool? FirstCut { get; set; }

    public bool? Inline { get; set; }

    public int? LanBanHanh { get; set; }

    public DateTime? NgayBaoCao { get; set; }

    public string? NguoiTao { get; set; }

    public DateTime? UserId { get; set; }

    public DateTime? NgayTao { get; set; }

    public string? TenQuanLyXuong { get; set; }

    public string? TenKiThuat { get; set; }

    public string? TenQanLyCat { get; set; }

    public string? TenQa { get; set; }

    public virtual ICollection<GyclKhacPhuc> GyclKhacPhucs { get; set; } = new List<GyclKhacPhuc>();

    public virtual ICollection<GyclQuyCachNpl> GyclQuyCachNpls { get; set; } = new List<GyclQuyCachNpl>();
}
