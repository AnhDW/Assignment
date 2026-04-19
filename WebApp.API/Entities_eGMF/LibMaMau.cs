using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class LibMaMau
{
    public long MauId { get; set; }

    public string? MaMau { get; set; }

    public long? KhidLocal { get; set; }

    public string? NhaMay { get; set; }
}
