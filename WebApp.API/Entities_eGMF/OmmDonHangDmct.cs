using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class OmmDonHangDmct
{
    public long Id { get; set; }

    public string? MaChungLoai { get; set; }

    public long? Dhid { get; set; }

    public string? TenSize { get; set; }

    public int? Sttsize { get; set; }

    public int? TiLe { get; set; }

    public double? DinhMucSoDo { get; set; }

    public string? MatVatTuGhep { get; set; }

    public long? Poid { get; set; }

    public string? Item { get; set; }

    public string? SoDo { get; set; }

    public string? MauSanPham { get; set; }

    public int? ThuTuSoDo { get; set; }

    public int? SoLop { get; set; }

    public bool? IsLock { get; set; }

    public bool? IsDungChung { get; set; }

    public long? IdLocal { get; set; }

    public string? NhaMay { get; set; }

    public string? NhomSizeSoDo { get; set; }
}
