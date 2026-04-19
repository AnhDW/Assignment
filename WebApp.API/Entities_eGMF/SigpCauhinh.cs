using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class SigpCauhinh
{
    public int Id { get; set; }

    public string? Prefix { get; set; }

    public string? KiTuDau { get; set; }

    public string? IpSigpServer { get; set; }

    public string? TenDonVi { get; set; }
}
