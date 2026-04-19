using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class CuttingHoachToanLuuKhaiBaoDetailDanhSachPo
{
    public int Id { get; set; }

    public int? MasterId { get; set; }

    public int? Stt { get; set; }

    public string? Pono { get; set; }

    public string? Gach { get; set; }

    public string? Dan { get; set; }

    public string? MauSanPham { get; set; }
}
