using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiPro;

public partial class NvSoDoChuyenTramCongDoan
{
    public Guid Oid { get; set; }

    public int? ThoiGian { get; set; }

    public int? Stt { get; set; }

    public string? TenCongDoanTach { get; set; }

    public Guid? Tram { get; set; }

    public Guid? CongDoan { get; set; }

    public int? OptimisticLockField { get; set; }

    public Guid? ThietBi { get; set; }

    public Guid? CongDoanChuan { get; set; }

    public Guid? QuiTrinhChiTiet { get; set; }

    public bool? TonChuDong { get; set; }
    
    public int? TonToiDa { get; set; }

    public virtual DmCongDoan? CongDoanNavigation { get; set; }

    public virtual DmCongDoanChuan? CongDoanChuanNavigation { get; set; }

    public virtual ICollection<NvHeSoSoDoChuyenChiTiet> NvHeSoSoDoChuyenChiTiets { get; set; } = new List<NvHeSoSoDoChuyenChiTiet>();

    public virtual NvSoDoChuyenTram? TramNavigation { get; set; }
}
