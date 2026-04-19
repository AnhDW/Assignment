using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class CuttingPhieuGiacSoDoChiTiet
{
    public long Id { get; set; }

    public long? PhieuGiacSoDoId { get; set; }

    public string? NguyenLieu { get; set; }

    public string? Size { get; set; }

    public string? Kho { get; set; }

    public double? DinhMuc { get; set; }

    public int? SoSoDo { get; set; }

    public double? SltungSoDo { get; set; }

    public double? TieuHaoSoDo { get; set; }

    public string? NguoiLap { get; set; }

    public string? GhiChu { get; set; }
}
