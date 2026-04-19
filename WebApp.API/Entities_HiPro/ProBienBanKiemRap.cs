using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiPro;

public partial class ProBienBanKiemRap
{
    public long Id { get; set; }

    public string? MaSanPham { get; set; }

    public long? Dhid { get; set; }

    public string? NguoiTao { get; set; }

    public DateTime? NgayTao { get; set; }

    public string? DieuChinhRap { get; set; }

    public string? LuuY { get; set; }

    public string? NhanXetChung { get; set; }

    public string? KetQuaTestVai { get; set; }

    public bool? DuDieuKienVaoChuyen { get; set; }

    public string? KhachHang { get; set; }

    public string? Rap { get; set; }

    public string? DonVi { get; set; }

    public int? Version { get; set; }

    public bool? IsRaChuyen { get; set; }

    public string? Machungloai { get; set; }
}
