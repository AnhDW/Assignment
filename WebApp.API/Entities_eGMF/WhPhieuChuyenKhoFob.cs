using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class WhPhieuChuyenKhoFob
{
    public long PhieuChuyenKhoId { get; set; }

    public string? SoPhieuChuyen { get; set; }

    public long? TuKhoId { get; set; }

    public long? DenKhoId { get; set; }

    public string? LyDoChuyen { get; set; }

    public string? LoaiPhieuChuyen { get; set; }

    public DateTime? NgayChuyen { get; set; }

    public string? TinhTrang { get; set; }

    public long? Dhid { get; set; }

    public string? MaHang { get; set; }

    public string? NhomPo { get; set; }

    public long? Khid { get; set; }

    public long? Hdid { get; set; }

    public DateTime? NgayTao { get; set; }

    public string? NguoiTaoTen { get; set; }

    public long? NguoiTaoId { get; set; }

    public long? HinhThucXuat { get; set; }

    public long? HinhThucNhap { get; set; }

    public int? IdNguoiNhanHang { get; set; }
}
