using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class LibContentNpl
{
    public long ContentId { get; set; }

    public string? MaContent { get; set; }

    public long? KhidLocal { get; set; }

    public string? NhaMay { get; set; }
}
