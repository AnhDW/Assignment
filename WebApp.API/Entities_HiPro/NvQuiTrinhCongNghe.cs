using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiPro;

public partial class NvQuiTrinhCongNghe
{
    public Guid Oid { get; set; }
    public string? SoPhieu { get; set; }
    public DateTime? NgayTao { get; set; }
    public int? LaoDongDinhBien { get; set; }
    public int? ThoiGianLamViec { get; set; }
    public Guid? SanPham { get; set; }
    public int? OptimisticLockField { get; set; }
    public Guid? SanPhamPo { get; set; }
    public string? ChungLoai { get; set; }
    public int? ThoiGianCheTao { get; set; }
    public double? NangSuatBinhQuan { get; set; }
    public double? NangSuatLaoDongChuyen { get; set; }
    public double? NhipDoSanXuat { get; set; }
    public Guid? ThoiGianLamViecDm { get; set; }
    public Guid? CreatedBy { get; set; }
    public DateTime? CreatedOn { get; set; }
    public Guid? UpdatedBy { get; set; }
    public DateTime? UpdatedOn { get; set; }
    public string? SanPhamCungCauTruc { get; set; }
    public Guid? ChungLoaiChiTiet { get; set; }

    public virtual DmChungLoaiSanPham? ChungLoaiChiTietNavigation { get; set; }
    public virtual PermissionPolicyUser? CreatedByNavigation { get; set; }

    public virtual ICollection<NvQuiTrinhCongNgheChiTiet> NvQuiTrinhCongNgheChiTiets { get; set; } = new List<NvQuiTrinhCongNgheChiTiet>();
    public virtual ICollection<NvSoDoChuyen> NvSoDoChuyens { get; set; } = new List<NvSoDoChuyen>();

    public virtual DmSanPham? SanPhamNavigation { get; set; }
    public virtual DmSanPhamPo? SanPhamPoNavigation { get; set; }
    public virtual DmThoiGianLamViec? ThoiGianLamViecDmNavigation { get; set; }
    public virtual PermissionPolicyUser? UpdatedByNavigation { get; set; }
}
