using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiPro;

public partial class DmCongDoan
{
    public Guid Oid { get; set; }

    public string? MaCongDoan { get; set; }

    public string? TenCongDoan { get; set; }

    public int? CapBacCongDoan { get; set; }

    public int? ThoiGian { get; set; }

    public Guid? CreatedBy { get; set; }

    public DateTime? CreatedOn { get; set; }

    public Guid? UpdatedBy { get; set; }

    public DateTime? UpdatedOn { get; set; }

    public Guid? CumCongDoan { get; set; }

    public int? OptimisticLockField { get; set; }

    public int? Gcrecord { get; set; }

    public Guid? ViTri { get; set; }

    public Guid? QuyCachDo { get; set; }

    public Guid? DinhMuc { get; set; }

    public Guid? ChiTiet { get; set; }

    public Guid? ThoiGian1 { get; set; }

    public Guid? QuyCach { get; set; }

    public Guid? CongDoan { get; set; }

    public Guid? ThietBi { get; set; }

    public double? HeSo { get; set; }

    public virtual DmChiTiet? ChiTietNavigation { get; set; }

    public virtual DmCongDoanChuan? CongDoanNavigation { get; set; }

    public virtual PermissionPolicyUser? CreatedByNavigation { get; set; }

    public virtual DmCumCongDoan? CumCongDoanNavigation { get; set; }

    public virtual DmDinhMuc? DinhMucNavigation { get; set; }

    public virtual ICollection<NvQuiTrinhCongNgheChiTiet> NvQuiTrinhCongNgheChiTiets { get; set; } = new List<NvQuiTrinhCongNgheChiTiet>();

    public virtual ICollection<NvQuiTrinhCongNgheDonGiaChiTiet> NvQuiTrinhCongNgheDonGiaChiTiets { get; set; } = new List<NvQuiTrinhCongNgheDonGiaChiTiet>();

    public virtual ICollection<NvSoDoChuyenTramCongDoan> NvSoDoChuyenTramCongDoans { get; set; } = new List<NvSoDoChuyenTramCongDoan>();

    public virtual QuyCachDo? QuyCachDoNavigation { get; set; }

    public virtual DmQuyCach? QuyCachNavigation { get; set; }

    public virtual DmChungLoaiThietBi? ThietBiNavigation { get; set; }

    public virtual DmThoiGian? ThoiGian1Navigation { get; set; }

    public virtual PermissionPolicyUser? UpdatedByNavigation { get; set; }

    public virtual DmViTri? ViTriNavigation { get; set; }
}
