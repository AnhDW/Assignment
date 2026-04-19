using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class CuttingPhieuHoachToanThayThanChiTiet
{
    public long Id { get; set; }

    public long? IdPhieuThayThan { get; set; }

    public long? IdPhieuHachToan { get; set; }

    public string? MaCay { get; set; }

    public string? MauLot { get; set; }

    public double? ThuHoiMot { get; set; }

    public double? ThuHoiHai { get; set; }

    public double? ThuHoiBa { get; set; }

    public double? ThayThan { get; set; }
}
