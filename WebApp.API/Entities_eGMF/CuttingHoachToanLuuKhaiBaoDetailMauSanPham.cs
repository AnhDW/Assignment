using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class CuttingHoachToanLuuKhaiBaoDetailMauSanPham
{
    public int Id { get; set; }

    public int? MasterId { get; set; }

    public int? Stt { get; set; }

    public string? MauSanPham { get; set; }
}
