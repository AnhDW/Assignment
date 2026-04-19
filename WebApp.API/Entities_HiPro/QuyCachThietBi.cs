using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiPro;

public partial class QuyCachThietBi
{
    public Guid Oid { get; set; }

    public long? Id { get; set; }

    public string? MaQuyCach { get; set; }

    public string? TenQuyCach { get; set; }

    public bool? IsActive { get; set; }

    public int? OptimisticLockField { get; set; }

    public virtual ICollection<DmChungLoaiThietBi> DmChungLoaiThietBis { get; set; } = new List<DmChungLoaiThietBi>();

    public virtual ICollection<NvQuiTrinhCongNgheChiTiet> NvQuiTrinhCongNgheChiTiets { get; set; } = new List<NvQuiTrinhCongNgheChiTiet>();
}
