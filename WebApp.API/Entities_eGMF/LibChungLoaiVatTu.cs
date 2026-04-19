using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class LibChungLoaiVatTu
{
    public long Clvtid { get; set; }

    public string? MaChungLoai { get; set; }

    public string? TenChungLoai { get; set; }

    public long? NguoiTao { get; set; }

    public string? TenNguoiTao { get; set; }

    public DateTime? NgayTao { get; set; }

    public long? Tkid { get; set; }

    public string? LoaiNpl { get; set; }

    public int? ThuTuTrenThongTinTiLeSoDo { get; set; }

    public string? Mvt { get; set; }

    public string? Mvt2 { get; set; }

    public string? NhomChungLoai { get; set; }

    public long? KhidLocal { get; set; }

    public string? NhaMay { get; set; }

    public bool? IsHoanThanh { get; set; }

    public string? MaHoaKeToan { get; set; }
}
