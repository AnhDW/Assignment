using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class LibBangMaMau
{
    public long MauId { get; set; }

    public string? MaMau { get; set; }

    public string? TenMau { get; set; }

    public long? IdNhomMaMau { get; set; }
}
