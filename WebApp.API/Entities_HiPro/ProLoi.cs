using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiPro;

public partial class ProLoi
{
    public long Id { get; set; }

    public string? MaLoi { get; set; }

    public string? CusCode { get; set; }

    public string? TenLoi { get; set; }

    public string? TenTiengAnh { get; set; }

    public string? Label { get; set; }

    public int? Stt { get; set; }

    public string? MauSac { get; set; }

    public bool? Qc { get; set; }

    public bool? Qa { get; set; }

    public bool? Checked { get; set; }

    public string? GhiChu { get; set; }

    public long? ProCumLoiId { get; set; }

    public virtual ProCumLoi? ProCumLoi { get; set; }

    public virtual ICollection<ProFinalChiTietLoi> ProFinalChiTietLois { get; set; } = new List<ProFinalChiTietLoi>();

    public virtual ICollection<ProNsclChiTietLoi> ProNsclChiTietLois { get; set; } = new List<ProNsclChiTietLoi>();

    public virtual ICollection<ProRefinalCcChiTietLoi> ProRefinalCcChiTietLois { get; set; } = new List<ProRefinalCcChiTietLoi>();

    public virtual ICollection<ProRefinalChiTietLoi> ProRefinalChiTietLois { get; set; } = new List<ProRefinalChiTietLoi>();
}
