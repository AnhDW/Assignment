using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiPro;

public partial class NvQuiTrinhCongNgheDonGium
{
    public Guid Oid { get; set; }

    public string? SoPhieu { get; set; }

    public DateTime? NgayTao { get; set; }

    public int? LaoDongDinhBien { get; set; }

    public int? ThoiGianLamViec { get; set; }

    public int? ThoiGianCheTao { get; set; }

    public double? NangSuatBinhQuan { get; set; }

    public double? NangSuatLaoDongChuyen { get; set; }

    public double? NhipDoSanXuat { get; set; }

    public string? ChungLoai { get; set; }

    public Guid? SanPhamPo { get; set; }

    public Guid? SanPham { get; set; }

    public int? OptimisticLockField { get; set; }

    public Guid? ThoiGianLamViecDm { get; set; }

    public virtual ICollection<NvQuiTrinhCongNgheDonGiaChiTiet> NvQuiTrinhCongNgheDonGiaChiTiets { get; set; } = new List<NvQuiTrinhCongNgheDonGiaChiTiet>();

    public virtual DmSanPham? SanPhamNavigation { get; set; }

    public virtual DmSanPhamPo? SanPhamPoNavigation { get; set; }

    public virtual DmThoiGianLamViec? ThoiGianLamViecDmNavigation { get; set; }
}
