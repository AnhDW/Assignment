using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiPro;

public partial class NvLaoDongNgay
{
    public Guid Oid { get; set; }

    public Guid? XiNghiep { get; set; }

    public DateTime? NgaySanXuat { get; set; }

    public Guid? LaoDongNgayChiTiets { get; set; }

    public int? OptimisticLockField { get; set; }

    public virtual NvLaoDongNgayChiTiet? LaoDongNgayChiTietsNavigation { get; set; }

    public virtual ICollection<NvLaoDongNgayChiTiet> NvLaoDongNgayChiTiets { get; set; } = new List<NvLaoDongNgayChiTiet>();

    public virtual DmXiNghiep? XiNghiepNavigation { get; set; }
}
