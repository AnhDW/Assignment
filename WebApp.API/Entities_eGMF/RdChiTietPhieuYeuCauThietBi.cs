using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class RdChiTietPhieuYeuCauThietBi
{
    public long Cttbid { get; set; }

    public long? Pycid { get; set; }

    public string? MaMay { get; set; }

    public string? TenMay { get; set; }

    public string? HienTrang { get; set; }

    public int? SoLuongCan { get; set; }

    public string? QuiCach { get; set; }

    public int? SoLuongCanDoi { get; set; }

    public string? ViTri { get; set; }

    public int? SoLuongMay { get; set; }

    public int? TongSlkim { get; set; }

    public int? TraNhan { get; set; }

    public int? TangSl { get; set; }

    public int? GiamSl { get; set; }

    public string? TenCongCu { get; set; }

    public string? QuiCachCongCu { get; set; }

    public int? Slcan { get; set; }

    public int? SoLuongBoSung { get; set; }

    public string? GhiChu { get; set; }
}
