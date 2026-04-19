using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiPro;

public partial class ProIssueLoi
{
    public long Id { get; set; }

    public string? MaLoi { get; set; }

    public string? CusCode { get; set; }

    public string? TenLoi { get; set; }

    public string? TenTiengAnh { get; set; }

    public string? Label { get; set; }

    public int? Stt { get; set; }

    public string? MauSac { get; set; }

    public string? GhiChu { get; set; }

    public long? ProIssueCumLoiId { get; set; }

    public virtual ProIssueCumLoi? ProIssueCumLoi { get; set; }
}
