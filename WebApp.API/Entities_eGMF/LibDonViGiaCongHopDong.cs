using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class LibDonViGiaCongHopDong
{
    public long HopDongGcid { get; set; }

    public long? Dvgcid { get; set; }

    public string? SoHopDongGiaCong { get; set; }

    public DateTime? NgayHetHan { get; set; }
}
