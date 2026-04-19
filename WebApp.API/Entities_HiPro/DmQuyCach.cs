using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiPro;

public partial class DmQuyCach
{
    public Guid Oid { get; set; }

    public string? MoTa { get; set; }

    public int? ThuTu { get; set; }

    public int? OptimisticLockField { get; set; }

    public int? Gcrecord { get; set; }

    public virtual ICollection<DmCongDoan> DmCongDoans { get; set; } = new List<DmCongDoan>();

    public virtual ICollection<NvQuiTrinhCongNgheChiTiet> NvQuiTrinhCongNgheChiTiets { get; set; } = new List<NvQuiTrinhCongNgheChiTiet>();

    public virtual ICollection<NvQuiTrinhCongNgheDonGiaChiTiet> NvQuiTrinhCongNgheDonGiaChiTiets { get; set; } = new List<NvQuiTrinhCongNgheDonGiaChiTiet>();
}
