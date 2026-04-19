using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class SmFinalKh
{
    public long Fid { get; set; }

    public string? MaHangXuat { get; set; }

    public string? StyleNo { get; set; }

    public string? Logo { get; set; }

    public int? SoLuong { get; set; }

    public string? NoiDen { get; set; }

    public DateOnly? NgayNhanUcc { get; set; }

    public DateOnly? NgayXacNhanFa { get; set; }

    public DateOnly? RevisedExFtyDate { get; set; }

    public int? NangSuatTbkh { get; set; }

    public int? NangSuatTbthucTe { get; set; }

    public string? GhiChu { get; set; }

    public long? NguoiTao { get; set; }

    public string? TenNguoiTao { get; set; }

    public DateTime? NgayTao { get; set; }

    public long? Tkid { get; set; }

    public DateOnly? NhaMayXacNhanNgayKiemFa { get; set; }
}
