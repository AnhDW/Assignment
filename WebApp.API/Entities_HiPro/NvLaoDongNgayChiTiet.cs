using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiPro;

public partial class NvLaoDongNgayChiTiet
{
    public Guid Oid { get; set; }

    public int? SoLuongLaoDong { get; set; }

    public Guid? CumChuyen { get; set; }

    public int? OptimisticLockField { get; set; }

    public Guid? LaoDongNgay { get; set; }

    public Guid? ChiTietLaoDong { get; set; }

    public bool? TuDongTaoDanhSachLaoDong { get; set; }

    public int? Stt { get; set; }

    public virtual NvLaoDongNgayChiTietLaoDong? ChiTietLaoDongNavigation { get; set; }

    public virtual DmChuyen? CumChuyenNavigation { get; set; }

    public virtual NvLaoDongNgay? LaoDongNgayNavigation { get; set; }

    public virtual ICollection<NvLaoDongNgayChiTietLaoDong> NvLaoDongNgayChiTietLaoDongs { get; set; } = new List<NvLaoDongNgayChiTietLaoDong>();

    public virtual ICollection<NvLaoDongNgay> NvLaoDongNgays { get; set; } = new List<NvLaoDongNgay>();
}
