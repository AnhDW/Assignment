using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiPro;

public partial class NvSoDoChuyenTramSoMayThietBiBanHanh
{
    public Guid Oid { get; set; }

    public Guid? CreatedBy { get; set; }

    public DateTime? CreatedOn { get; set; }

    public Guid? UpdatedBy { get; set; }

    public DateTime? UpdatedOn { get; set; }

    public string? MaThietBi { get; set; }

    public string? SoDoChuyen { get; set; }

    public string? TenTram { get; set; }

    public int? Stttram { get; set; }

    public int? OptimisticLockField { get; set; }

    public string? SoundPlayerTopic { get; set; }

    public int? MaChuyen { get; set; }

    public int? Stt { get; set; }

    public virtual PermissionPolicyUser? CreatedByNavigation { get; set; }

    public virtual PermissionPolicyUser? UpdatedByNavigation { get; set; }
}
