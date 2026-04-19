using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class LibCareNpl
{
    public long CareId { get; set; }

    public string? TenCare { get; set; }

    public long? KhidLocal { get; set; }

    public string? NhaMay { get; set; }
}
