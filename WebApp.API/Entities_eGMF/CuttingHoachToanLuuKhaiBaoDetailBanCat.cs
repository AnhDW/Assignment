using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class CuttingHoachToanLuuKhaiBaoDetailBanCat
{
    public int Id { get; set; }

    public int? MasterId { get; set; }

    public string? SoPhieu { get; set; }

    public string? NuocXuat { get; set; }

    public string? ThuTuPhieu { get; set; }

    public string? SoDo { get; set; }

    public string? SoLop { get; set; }

    public string? MauSanPham { get; set; }

    public string? ThuTuSoDo { get; set; }

    public long? IdbanCat { get; set; }

    public string? PhanTramCoRut { get; set; }

    public string? SoChungTu { get; set; }

    public long? ChuyenId { get; set; }

    public long? IdbanCatCha { get; set; }

    public int? SoLuongSanPham { get; set; }

    public string? Poids { get; set; }

    public double? RongSoDo { get; set; }

    public double? DaiSoDo { get; set; }

    public long? Poid { get; set; }

    public int? Stt { get; set; }

    public string? Tone { get; set; }

    public string? NhomSizeSoDo { get; set; }

    public long? PhieuHachToanIdBanHanh { get; set; }
}
