using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class LibFileAnhPhieuDieuTiet
{
    public long Idanh { get; set; }

    public long? PhieuDieuTiet { get; set; }

    public byte[]? FileAnh { get; set; }

    public string? KieuDuLieu { get; set; }

    public string? TenFile { get; set; }
}
