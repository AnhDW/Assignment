using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class WhPhieuNhapKhoKhac
{
    public long PhieuNhapKhoKhacId { get; set; }

    public string? MaSoPhieuNhap { get; set; }

    public long? Kid { get; set; }

    public DateTime? NgayNhapKho { get; set; }

    public string? NguoiTao { get; set; }

    public string? GhiChu { get; set; }

    public string? NguoiDuyet { get; set; }

    public long? IdNguoiDuyet { get; set; }

    public DateTime? NgayDuyet { get; set; }

    public int? DaXacNhan { get; set; }

    public bool? DaLayDuLieu { get; set; }

    public virtual ICollection<WhPhieuNhapKhoKhacChiTiet> WhPhieuNhapKhoKhacChiTiets { get; set; } = new List<WhPhieuNhapKhoKhacChiTiet>();
}
