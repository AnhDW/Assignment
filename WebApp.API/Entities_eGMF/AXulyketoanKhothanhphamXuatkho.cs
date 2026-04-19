using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class AXulyketoanKhothanhphamXuatkho
{
    public int Id { get; set; }

    public string? KhachHang { get; set; }

    public string? HopDong { get; set; }

    public string? LoaiHopDong { get; set; }

    public string? MaHangPo { get; set; }

    public string? TenHangHoa { get; set; }

    public int? SoLuongXuat { get; set; }

    public DateOnly? NgayXuat { get; set; }

    public string? SoChungTu { get; set; }

    public string? Pono { get; set; }

    public string? TenCum { get; set; }

    public string? Gach { get; set; }
}
