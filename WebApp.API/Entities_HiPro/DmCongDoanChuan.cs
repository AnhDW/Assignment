using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiPro;

public partial class DmCongDoanChuan
{
    public Guid Oid { get; set; }

    public string? MaCongDoan { get; set; }

    public string? TenCongDoan { get; set; }

    public int? CapBacCongDoan { get; set; }

    public Guid? CreatedBy { get; set; }

    public DateTime? CreatedOn { get; set; }

    public Guid? UpdatedBy { get; set; }

    public DateTime? UpdatedOn { get; set; }

    public int? OptimisticLockField { get; set; }

    public double? HeSo { get; set; }

    public virtual PermissionPolicyUser? CreatedByNavigation { get; set; }

    public virtual ICollection<DmCongDoanChuanSam> DmCongDoanChuanSams { get; set; } = new List<DmCongDoanChuanSam>();

    public virtual ICollection<DmCongDoan> DmCongDoans { get; set; } = new List<DmCongDoan>();

    public virtual ICollection<NvQuiTrinhCongNgheChiTiet> NvQuiTrinhCongNgheChiTiets { get; set; } = new List<NvQuiTrinhCongNgheChiTiet>();

    public virtual ICollection<NvQuiTrinhCongNgheDonGiaChiTiet> NvQuiTrinhCongNgheDonGiaChiTiets { get; set; } = new List<NvQuiTrinhCongNgheDonGiaChiTiet>();

    public virtual ICollection<NvSoDoChuyenTramCongDoan> NvSoDoChuyenTramCongDoans { get; set; } = new List<NvSoDoChuyenTramCongDoan>();

    public virtual PermissionPolicyUser? UpdatedByNavigation { get; set; }
}
