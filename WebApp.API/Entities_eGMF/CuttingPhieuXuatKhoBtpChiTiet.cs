using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class CuttingPhieuXuatKhoBtpChiTiet
{
    public long ChiTietId { get; set; }

    public string? BarCode { get; set; }

    public long? PhieuXuatKhoBtpid { get; set; }
}
