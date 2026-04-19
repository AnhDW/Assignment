using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class WhPhieuXuatKhoKyNhan
{
    public long Id { get; set; }

    public string? MaPhieuXuatKho { get; set; }

    public byte[]? ChuKyNhan { get; set; }
}
