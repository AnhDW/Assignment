using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class WhDoKimChiTiet
{
    public long DoKimNplchiTietId { get; set; }

    public long? DoKimNplid { get; set; }

    public DateTime? NgayDo { get; set; }

    public string? Po { get; set; }

    public DateTime? ThoiGian { get; set; }

    public string? MaChungLoai { get; set; }

    public string? TenChungLoai { get; set; }

    public string? Item { get; set; }

    public string? MaMau { get; set; }

    public double? SoLuong { get; set; }

    public double? SoLuongKiem { get; set; }

    public bool? KetQuaDo { get; set; }

    public string? GhiChu { get; set; }

    public string? DienGiai { get; set; }

    public virtual WhDoKim? DoKimNpl { get; set; }
}
