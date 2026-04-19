using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class OmmPoSizeBreakDownGopSoDo
{
    public long Id { get; set; }

    public string? MaChungLoai { get; set; }

    public long? NhomCatId { get; set; }

    public string? MatVatTuGhep { get; set; }

    public string? Poids { get; set; }

    public string? MauSanPhams { get; set; }

    public string? SoDoGoc { get; set; }

    public int? ThuTuSoDoGoc { get; set; }

    public string? MauSanPhamGoc { get; set; }

    public int? SoLopGoc { get; set; }

    public string? SoDoGopVao { get; set; }

    public int? ThuTuSoDoGopVao { get; set; }

    public string? MauSanPhamGopVao { get; set; }

    public int? SoLopGopVao { get; set; }

    public string? NguoiTao { get; set; }

    public DateTime? ThoiGian { get; set; }

    public long? Poid { get; set; }
}
