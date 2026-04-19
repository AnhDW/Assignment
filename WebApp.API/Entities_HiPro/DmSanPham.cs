using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiPro;

public partial class DmSanPham
{
    public Guid Oid { get; set; }

    public string? MaSanPham { get; set; }

    public string? MaDonHang { get; set; }

    public int? SoLuongSanXuat { get; set; }

    public string? HinhMatTruocUrl { get; set; }

    public string? HinhMatSauUrl { get; set; }

    public long? Dhid { get; set; }

    public Guid? KhachHang { get; set; }

    public Guid? ChungLoaiSanPham { get; set; }

    public int? OptimisticLockField { get; set; }

    public string? Po { get; set; }

    public string? MauSanPham { get; set; }

    public string? Mua { get; set; }

    public double? DonGia { get; set; }

    public virtual DmChungLoaiSanPham? ChungLoaiSanPhamNavigation { get; set; }

    public virtual ICollection<DmHinhSanPham> DmHinhSanPhams { get; set; } = new List<DmHinhSanPham>();

    public virtual ICollection<DmSanPhamPo> DmSanPhamPos { get; set; } = new List<DmSanPhamPo>();

    public virtual DmKhachHang? KhachHangNavigation { get; set; }

    public virtual ICollection<NvQuiTrinhCongNgheDonGium> NvQuiTrinhCongNgheDonGia { get; set; } = new List<NvQuiTrinhCongNgheDonGium>();

    public virtual ICollection<NvQuiTrinhCongNghe> NvQuiTrinhCongNghes { get; set; } = new List<NvQuiTrinhCongNghe>();
}
