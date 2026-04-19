using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiPro;

public partial class ProFinal
{
    public long Id { get; set; }

    public long? KhxhId { get; set; }

    public string? MaHang { get; set; }

    public string? PoNo { get; set; }

    public DateTime? NgayKiemFinal { get; set; }

    public string? TenChuyen { get; set; }

    public DateTime? NgayGioKiem { get; set; }

    public int? SoLuongKiemAql { get; set; }

    public int? SoLuong { get; set; }

    public double? DoAm { get; set; }

    public int? TongSoLoi { get; set; }

    public int? SoThuTuThung { get; set; }

    public string? DoKimMd { get; set; }

    public string? Aql { get; set; }

    public int? MaxLoiChoPhep { get; set; }

    public bool? Completed { get; set; }

    public int? SoLuongPoKiem { get; set; }

    public bool? Pass { get; set; }

    public string? NguoiKiem { get; set; }

    public virtual ICollection<ProFinalChiTietLoi> ProFinalChiTietLois { get; set; } = new List<ProFinalChiTietLoi>();
}
