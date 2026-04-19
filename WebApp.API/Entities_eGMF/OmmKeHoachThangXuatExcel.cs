using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class OmmKeHoachThangXuatExcel
{
    public int Id { get; set; }

    public int? Stt { get; set; }

    public string? TieuDeVn { get; set; }

    public string? TieuDeEn { get; set; }

    public string? LoaiDuLieu { get; set; }

    public string? FormatCell { get; set; }

    public string? FileName { get; set; }
}
