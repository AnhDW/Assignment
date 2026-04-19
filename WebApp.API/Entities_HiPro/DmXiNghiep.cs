using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiPro;

public partial class DmXiNghiep
{
    public Guid Oid { get; set; }

    public string? MaXiNghiep { get; set; }

    public string? TenXiNghiep { get; set; }

    public int? OptimisticLockField { get; set; }

    public int? Gcrecord { get; set; }

    public Guid? CongTy { get; set; }

    public string? SoundPlayerTopic { get; set; }

    public virtual ChHoSoCongTy? CongTyNavigation { get; set; }

    public virtual ICollection<DmChuyen> DmChuyens { get; set; } = new List<DmChuyen>();

    public virtual ICollection<EmployeeTaiKhoanDmXiNghiepXiNghiep> EmployeeTaiKhoanDmXiNghiepXiNghieps { get; set; } = new List<EmployeeTaiKhoanDmXiNghiepXiNghiep>();

    public virtual ICollection<NvLaoDongNgay> NvLaoDongNgays { get; set; } = new List<NvLaoDongNgay>();
}
