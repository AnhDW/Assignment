using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class CuttingListDanhSoChiTietChuyenXacNhanDongBoChiTietIn
{
    public long Id { get; set; }

    public long? Dhid { get; set; }

    public string? Poids { get; set; }

    public string? NhomPo { get; set; }

    public string? LoaiNguyenLieu { get; set; }

    public string? MauSanPham { get; set; }

    public int? SoLuong { get; set; }

    public long? ChuyenId { get; set; }

    public string? CumPo { get; set; }

    public string? Stt { get; set; }

    public bool? DaIn { get; set; }

    public long? NhomCatId { get; set; }

    public string? Size { get; set; }

    public int? ThuTu { get; set; }
}
