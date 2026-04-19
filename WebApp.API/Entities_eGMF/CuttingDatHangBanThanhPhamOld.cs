using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class CuttingDatHangBanThanhPhamOld
{
    public long Dhbtpid { get; set; }

    public string? MaPhieuBtp { get; set; }

    public long? ListDanhSoId { get; set; }

    public string? MaHang { get; set; }

    public DateTime? NgayTao { get; set; }

    public string? DanhSachPo { get; set; }

    public long? NguoiTao { get; set; }

    public string? TenNguoiTao { get; set; }

    public long? Ddhid { get; set; }

    public string? TinhTrang { get; set; }

    public DateTime? NgayXacNhan { get; set; }

    public long? NguoiXacNhan { get; set; }

    public string? TenNguoiXacNhan { get; set; }

    public long? ChuyenId { get; set; }

    public string? LoaiHinh { get; set; }

    public DateTime? NgayGiaoYeuCau { get; set; }

    public string? GhiChu { get; set; }

    public string? ChungLoaiDatKem { get; set; }

    public bool? IsIn { get; set; }

    public bool? IsTheu { get; set; }

    public bool? IsEpNhan { get; set; }

    public string? GhiChu1 { get; set; }

    public virtual ICollection<CuttingBanThanhPhamChiTietOld> CuttingBanThanhPhamChiTietOlds { get; set; } = new List<CuttingBanThanhPhamChiTietOld>();
}
