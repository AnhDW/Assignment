using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class CuttingBaoCaoDoKimGonDungTheuChiTiet
{
    public long Id { get; set; }

    public long? IdMaster { get; set; }

    public DateTime? NgayDo { get; set; }

    public string? Gio { get; set; }

    public string? ChungLoai { get; set; }

    public string? ChiTiet { get; set; }

    public int? SoLuongKiem { get; set; }

    public int? LuyKe { get; set; }

    public bool? KetQua { get; set; }

    public string? GhiChu { get; set; }

    public string? NguoiKiem { get; set; }
}
