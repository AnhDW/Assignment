using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiPro;

public partial class NvHeSoSoDoChuyen
{
    public long Id { get; set; }

    public string? SoPhieu { get; set; }

    public DateTime? NgayBanHanh { get; set; }

    public Guid? SoDoChuyen { get; set; }

    public int? QuanLyTo { get; set; }

    public int? LaoDongDuPhong { get; set; }

    public DateTime? NgayXepChuyen { get; set; }

    public DateTime? NgayThucHien { get; set; }

    public int? Lan { get; set; }

    public string? TrangThai { get; set; }

    public string? TenChuyen { get; set; }

    public string? MaHang { get; set; }

    public int? LaoDongDinhBien { get; set; }

    public int? ThoiGianCheTao { get; set; }

    public double? NangSuatLaoDongChuyen { get; set; }

    public double? NhipDoSanXuat { get; set; }

    public double? NangSuatBinhQuan { get; set; }

    public double? TongHeSo { get; set; }

    public int? TongSoLaoDong { get; set; }

    public Guid? Chuyen { get; set; }

    public virtual ICollection<NvHeSoSoDoChuyenChiTiet> NvHeSoSoDoChuyenChiTiets { get; set; } = new List<NvHeSoSoDoChuyenChiTiet>();
}
