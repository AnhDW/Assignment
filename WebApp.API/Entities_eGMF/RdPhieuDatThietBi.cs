using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class RdPhieuDatThietBi
{
    public long Pycid { get; set; }

    public string? MaPhieu { get; set; }

    public string? Chuyen { get; set; }

    public DateTime? NgayTaoPhieu { get; set; }

    public string? NguoiTao { get; set; }

    public long? Dhid { get; set; }

    public string? DonHang { get; set; }

    public DateTime? NgayDat { get; set; }

    public DateTime? NgayGiao { get; set; }

    public DateTime? NgayTra { get; set; }

    public long? Qtid { get; set; }
}
