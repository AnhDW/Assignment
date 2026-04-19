using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiPro;

public partial class DmSanPhamPo
{
    public Guid Oid { get; set; }

    public string? Po { get; set; }

    public string? MauSanPham { get; set; }

    public Guid? Mua { get; set; }

    public int? SoLuongSanXuat { get; set; }

    public long? Poid { get; set; }

    public long? Ctpoid { get; set; }

    public Guid? SanPham { get; set; }

    public int? OptimisticLockField { get; set; }

    public Guid? ChungLoaiSanPham { get; set; }

    public string? CumPo { get; set; }

    public virtual DmChungLoaiSanPham? ChungLoaiSanPhamNavigation { get; set; }

    public virtual DmMua? MuaNavigation { get; set; }

    public virtual ICollection<NvKeHoachSanXuat> NvKeHoachSanXuats { get; set; } = new List<NvKeHoachSanXuat>();

    public virtual ICollection<NvNhapChiTietNangSuatMaster> NvNhapChiTietNangSuatMasters { get; set; } = new List<NvNhapChiTietNangSuatMaster>();

    public virtual ICollection<NvQuiTrinhCongNgheDonGium> NvQuiTrinhCongNgheDonGia { get; set; } = new List<NvQuiTrinhCongNgheDonGium>();

    public virtual ICollection<NvQuiTrinhCongNghe> NvQuiTrinhCongNghes { get; set; } = new List<NvQuiTrinhCongNghe>();

    public virtual DmSanPham? SanPhamNavigation { get; set; }
}
