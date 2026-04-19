using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class FgNhapKhoTemSize
{
    public long IdNhapKhoSbd { get; set; }

    public long? Sbdid { get; set; }

    public long? Poid { get; set; }

    public long? ChuyenId { get; set; }

    public string? MaMau { get; set; }

    public int? SoLuongNhap { get; set; }

    public DateTime? ScanTime { get; set; }

    public long? NguoiTao { get; set; }

    public string? TenNguoiTao { get; set; }

    public DateTime? NgayNhapKho { get; set; }

    public long? Tkid { get; set; }

    public string? Barcode { get; set; }
}
