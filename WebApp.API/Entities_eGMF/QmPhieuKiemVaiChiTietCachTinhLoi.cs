using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class QmPhieuKiemVaiChiTietCachTinhLoi
{
    public long Id { get; set; }

    public string? TenLoi { get; set; }

    public string? ViTri { get; set; }

    public int? Loai { get; set; }
}
