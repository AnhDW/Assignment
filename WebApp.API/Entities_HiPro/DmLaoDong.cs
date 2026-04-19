using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiPro;

public partial class DmLaoDong
{
    public Guid Oid { get; set; }

    public string? SoThe { get; set; }

    public string? HoTen { get; set; }

    public Guid? Chuyen { get; set; }

    public int? OptimisticLockField { get; set; }

    public int? Gcrecord { get; set; }

    public int? CapBacLaoDong { get; set; }

    public Guid? ChucVu { get; set; }

    public int? Stt { get; set; }

    public bool? DaNghi { get; set; }

    public bool? NghiThaiSan { get; set; }

    public bool? DaChuyenBp { get; set; }

    public string? Urlhinh { get; set; }

    public byte[]? Photo { get; set; }

    public virtual DmChucVu? ChucVuNavigation { get; set; }

    public virtual DmChuyen? ChuyenNavigation { get; set; }

    public virtual ICollection<NvLaoDongNgayChiTietLaoDong> NvLaoDongNgayChiTietLaoDongs { get; set; } = new List<NvLaoDongNgayChiTietLaoDong>();

    public virtual ICollection<NvSoDoChuyenTramLaoDong> NvSoDoChuyenTramLaoDongs { get; set; } = new List<NvSoDoChuyenTramLaoDong>();
}
