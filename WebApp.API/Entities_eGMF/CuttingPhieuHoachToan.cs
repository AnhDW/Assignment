using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class CuttingPhieuHoachToan
{
    public long PhieuHoachToanId { get; set; }

    public string? SoPhieu { get; set; }

    public DateTime? NgayThang { get; set; }

    public string? ThuTuPhieu { get; set; }

    public string? MaHang { get; set; }

    public string? LoaiNguyenLieu { get; set; }

    public string? CoVocSoDo { get; set; }

    public double? RongSoDo { get; set; }

    public double? KhoVaiThucTe { get; set; }

    public double? DaiSoDo { get; set; }

    public double? DaiBanTraiThucTe { get; set; }

    public long? NguoiTao { get; set; }

    public string? TenNguoiTao { get; set; }

    public DateTime? NgayTao { get; set; }

    public long? Tkid { get; set; }

    public long? NhomCatId { get; set; }

    public long? Dhid { get; set; }

    public long? ChuyenId { get; set; }

    public bool? DaHoachToan { get; set; }

    public bool? IsComputer { get; set; }

    public string? TinhTrang { get; set; }

    public string? SoPhieuCu { get; set; }

    public string? TrangThai { get; set; }

    public bool? DaXem { get; set; }

    public bool? DaDuyetCbmh { get; set; }

    public string? Cbmhduyet { get; set; }

    public DateTime? NgayGioDuyet { get; set; }

    public string? NoiDungXuLyThieuLop { get; set; }

    public string? ListPo { get; set; }

    public int? TongSoLopDaTrai { get; set; }

    public int? TongSoLop { get; set; }

    public string? PocoNuocXuat { get; set; }

    public string? NguoiHachToan { get; set; }

    public bool? IsCatXong { get; set; }

    public string? NguoiCapNhatCatXong { get; set; }

    public bool? IsCatBatDau { get; set; }

    public string? NguoiCapNhatCatBatDau { get; set; }

    public DateTime? NgatCatBatDau { get; set; }

    public DateTime? NgayCatXong { get; set; }

    public string? PhanTramCoRut { get; set; }

    public string? SoChungTu { get; set; }

    public int? Sttpht { get; set; }

    public string? Tone { get; set; }

    public string? GhiChu { get; set; }

    public string? NhomSizeSoDo { get; set; }

    public virtual ICollection<CuttingPhieuHoachToanChiTiet> CuttingPhieuHoachToanChiTiets { get; set; } = new List<CuttingPhieuHoachToanChiTiet>();

    public virtual ICollection<CuttingPhieuHoachToanMau> CuttingPhieuHoachToanMaus { get; set; } = new List<CuttingPhieuHoachToanMau>();
}
