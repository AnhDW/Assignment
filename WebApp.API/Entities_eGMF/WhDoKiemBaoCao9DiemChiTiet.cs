using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class WhDoKiemBaoCao9DiemChiTiet
{
    public long Id { get; set; }

    public long? IdMaster { get; set; }

    public DateTime? NgayTao { get; set; }

    public string? Gio { get; set; }

    public bool? A1 { get; set; }

    public bool? A2 { get; set; }

    public bool? A3 { get; set; }

    public bool? A4 { get; set; }

    public bool? A5 { get; set; }

    public bool? A6 { get; set; }

    public bool? A7 { get; set; }

    public bool? A8 { get; set; }

    public bool? A9 { get; set; }

    public string? TenNguoiKiemTra { get; set; }

    public long? IdNguoiKiemTra { get; set; }

    public bool? Tren1 { get; set; }

    public bool? Tren2 { get; set; }

    public bool? Giua1 { get; set; }

    public bool? Giua2 { get; set; }

    public bool? Duoi1 { get; set; }

    public bool? Duoi2 { get; set; }

    public int? Lan { get; set; }

    public int? Buoi { get; set; }
}
