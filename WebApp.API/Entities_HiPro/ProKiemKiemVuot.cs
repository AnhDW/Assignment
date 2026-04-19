using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiPro;

public partial class ProKiemKiemVuot
{
    public long Id { get; set; }

    public long? ProSanPhamId { get; set; }

    public long? ChuyenId { get; set; }

    public int? SoLuongDonHang { get; set; }

    public int? SoLuongVaoChuyen { get; set; }

    public int? SoLuongCat { get; set; }

    public int? SoLuongMayRa { get; set; }

    public int? SoLuongNhapKho { get; set; }

    public long? Dhid { get; set; }

    public string? MaHang { get; set; }

    public string? CumPo { get; set; }
}
