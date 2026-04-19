using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class OmmDonHangDinhMucChuanChiTiet
{
    public long Dmcctid { get; set; }

    public long? Dmcid { get; set; }

    public long? Vtid { get; set; }

    public string? MaChungLoai { get; set; }

    public string? TenChungLoai { get; set; }

    public string? Item { get; set; }

    public string? MaMau { get; set; }

    public string? ThanhPhan { get; set; }

    public string? KhoVatTu { get; set; }

    public string? Size { get; set; }

    public string? MaHq { get; set; }

    public string? Dvt { get; set; }

    public string? QuyCach { get; set; }

    public string? MatVatTuGhep { get; set; }

    public string? LoaiNpl { get; set; }

    public string? DienGiai { get; set; }

    public double? DinhMuc { get; set; }

    public long? NguoiTao { get; set; }

    public string? TenNguoiTao { get; set; }

    public DateTime? NgayTao { get; set; }

    public long? Tkid { get; set; }

    public long? Poctid { get; set; }

    public long? Clid { get; set; }

    public string? ContentNpl { get; set; }

    public string? Care { get; set; }

    public string? NgonNgu { get; set; }

    public virtual OmmDonHangPhienBanDinhMuc? Dmc { get; set; }
}
