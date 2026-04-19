using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class RdChiTietQuiTrinhCongNghe
{
    public long ChiTietQtid { get; set; }

    public long? Qtid { get; set; }

    public string? MaCd { get; set; }

    public string? TenCongDoan { get; set; }

    public int? CapBacCongDoan { get; set; }

    public int? ThoiGianCongNghe { get; set; }

    public string? MaLoaiMay { get; set; }

    public string? TenLoaiMay { get; set; }

    public int? Stt { get; set; }

    public virtual RdQuiTrinhCongNghe? Qt { get; set; }
}
