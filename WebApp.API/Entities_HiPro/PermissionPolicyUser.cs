using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiPro;

public partial class PermissionPolicyUser
{
    public Guid Oid { get; set; }

    public string? StoredPassword { get; set; }

    public bool? ChangePasswordOnFirstLogon { get; set; }

    public string? UserName { get; set; }

    public bool? IsActive { get; set; }

    public int? OptimisticLockField { get; set; }

    public int? Gcrecord { get; set; }

    public virtual ICollection<ChCauHinhMaSoPhieu> ChCauHinhMaSoPhieuCreatedByNavigations { get; set; } = new List<ChCauHinhMaSoPhieu>();

    public virtual ICollection<ChCauHinhMaSoPhieu> ChCauHinhMaSoPhieuUpdatedByNavigations { get; set; } = new List<ChCauHinhMaSoPhieu>();

    public virtual ICollection<DmCongDoanChuan> DmCongDoanChuanCreatedByNavigations { get; set; } = new List<DmCongDoanChuan>();

    public virtual ICollection<DmCongDoanChuanSam> DmCongDoanChuanSamCreatedByNavigations { get; set; } = new List<DmCongDoanChuanSam>();

    public virtual ICollection<DmCongDoanChuanSam> DmCongDoanChuanSamUpdatedByNavigations { get; set; } = new List<DmCongDoanChuanSam>();

    public virtual ICollection<DmCongDoanChuan> DmCongDoanChuanUpdatedByNavigations { get; set; } = new List<DmCongDoanChuan>();

    public virtual ICollection<DmCongDoan> DmCongDoanCreatedByNavigations { get; set; } = new List<DmCongDoan>();

    public virtual ICollection<DmCongDoan> DmCongDoanUpdatedByNavigations { get; set; } = new List<DmCongDoan>();

    public virtual ICollection<DmThietBiSam> DmThietBiSamCreatedByNavigations { get; set; } = new List<DmThietBiSam>();

    public virtual ICollection<DmThietBiSam> DmThietBiSamUpdatedByNavigations { get; set; } = new List<DmThietBiSam>();

    public virtual ICollection<NvQuiTrinhCongNghe> NvQuiTrinhCongNgheCreatedByNavigations { get; set; } = new List<NvQuiTrinhCongNghe>();

    public virtual ICollection<NvQuiTrinhCongNghe> NvQuiTrinhCongNgheUpdatedByNavigations { get; set; } = new List<NvQuiTrinhCongNghe>();

    public virtual ICollection<NvSoDoChuyenTramSoMayThietBiBanHanh> NvSoDoChuyenTramSoMayThietBiBanHanhCreatedByNavigations { get; set; } = new List<NvSoDoChuyenTramSoMayThietBiBanHanh>();

    public virtual ICollection<NvSoDoChuyenTramSoMayThietBiBanHanh> NvSoDoChuyenTramSoMayThietBiBanHanhUpdatedByNavigations { get; set; } = new List<NvSoDoChuyenTramSoMayThietBiBanHanh>();

    public virtual ICollection<NvSoDoChuyenTramSoMayThietBi> NvSoDoChuyenTramSoMayThietBiCreatedByNavigations { get; set; } = new List<NvSoDoChuyenTramSoMayThietBi>();

    public virtual ICollection<NvSoDoChuyenTramSoMayThietBi> NvSoDoChuyenTramSoMayThietBiUpdatedByNavigations { get; set; } = new List<NvSoDoChuyenTramSoMayThietBi>();

    public virtual ICollection<PermissionPolicyUserUsersPermissionPolicyRoleRole> PermissionPolicyUserUsersPermissionPolicyRoleRoles { get; set; } = new List<PermissionPolicyUserUsersPermissionPolicyRoleRole>();
}
