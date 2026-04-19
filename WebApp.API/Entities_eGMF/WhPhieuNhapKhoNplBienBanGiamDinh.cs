using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class WhPhieuNhapKhoNplBienBanGiamDinh
{
    public long Id { get; set; }

    public long IdPhieuNhap { get; set; }

    public DateOnly? NgayNhanHang { get; set; }

    public DateOnly? NgayGiaoHang { get; set; }

    public string? LenhDieuDong { get; set; }

    public string? Invoice { get; set; }

    public string? SoKien { get; set; }

    public string? MaChungTu { get; set; }

    public string? Tkhq { get; set; }

    public DateOnly? NgayKiem { get; set; }

    public DateOnly? NgayToKhai { get; set; }
}
