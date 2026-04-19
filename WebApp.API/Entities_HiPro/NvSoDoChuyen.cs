using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiPro;

public partial class NvSoDoChuyen
{
    public Guid Oid { get; set; }

    public string? SoPhieu { get; set; }

    public Guid? QuiTrinh { get; set; }

    public Guid? Chuyen { get; set; }

    public int? OptimisticLockField { get; set; }

    public bool? IsActived { get; set; }

    public int? ThoiGianLamViec { get; set; }

    public int? SoLaoDong { get; set; }

    public string? GhiChu { get; set; }

    public int? TiLeCanBangChuyenMucTieu { get; set; }

    //public int? SumTtgtk { get; set; }

    public virtual DmChuyen? ChuyenNavigation { get; set; }

    public virtual ICollection<NvSoDoChuyenFile> NvSoDoChuyenFiles { get; set; } = new List<NvSoDoChuyenFile>();

    public virtual ICollection<NvSoDoChuyenTram> NvSoDoChuyenTrams { get; set; } = new List<NvSoDoChuyenTram>();

    public virtual NvQuiTrinhCongNghe? QuiTrinhNavigation { get; set; }
}
