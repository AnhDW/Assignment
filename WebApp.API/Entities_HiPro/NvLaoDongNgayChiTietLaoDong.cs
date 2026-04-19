using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiPro;

public partial class NvLaoDongNgayChiTietLaoDong
{
    public Guid Oid { get; set; }

    public string? Chuyen { get; set; }

    public string? XiNghiep { get; set; }

    public Guid? LaoDongNgayChiTiet { get; set; }

    public Guid? LaoDong { get; set; }

    public int? OptimisticLockField { get; set; }

    public string? ChucVu { get; set; }

    public int? Stt { get; set; }

    public virtual DmLaoDong? LaoDongNavigation { get; set; }

    public virtual NvLaoDongNgayChiTiet? LaoDongNgayChiTietNavigation { get; set; }

    public virtual ICollection<NvLaoDongNgayChiTiet> NvLaoDongNgayChiTiets { get; set; } = new List<NvLaoDongNgayChiTiet>();
}
