using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class CuttingListDanhSo
{
    public long ListDanhSoId { get; set; }

    public string? SoPhieu { get; set; }

    public long? NhomCatId { get; set; }

    public long? Ddhid { get; set; }

    public string? MaHang { get; set; }

    public string? DanhSachPo { get; set; }

    public DateTime? NgayTao { get; set; }

    public string? TenNguoiTao { get; set; }

    public long? NguoiTao { get; set; }

    public long? Tkid { get; set; }

    public string? TinhTrang { get; set; }

    public int? LanBanHanh { get; set; }

    public long? ChuyenId { get; set; }

    public string? LoaiNguyenLieu { get; set; }

    public bool? LoaiNhap { get; set; }

    public long? NhaMayKhacId { get; set; }

    public DateOnly? NgayNhap { get; set; }

    public string? TacNghiepCat { get; set; }

    public bool? IsBanHanhChuyenMay { get; set; }

    public virtual ICollection<CuttingListDanhSoChiTiet> CuttingListDanhSoChiTiets { get; set; } = new List<CuttingListDanhSoChiTiet>();
}
