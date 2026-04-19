using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class BcBaoCaoHaiQuanNguyenLieu
{
    public long Id { get; set; }

    public DateTime? ThangBaoCao { get; set; }

    public int? Stt { get; set; }

    public string? KhachHang { get; set; }

    public string? MaHang { get; set; }

    public string? MaVatTu { get; set; }

    public string? ChungLoai { get; set; }

    public string? Dvt { get; set; }

    public double? Slmet { get; set; }

    public double? Slyard { get; set; }

    public string? HinhThuc { get; set; }

    public string? Dvsx { get; set; }

    public string? NoiTon { get; set; }

    public long? Dhid { get; set; }

    public string? NhomPo { get; set; }

    public long? Khid { get; set; }

    public string? MaHangGoc { get; set; }
}
