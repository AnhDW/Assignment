using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class OmmDonHangChungTu
{
    public long Id { get; set; }

    public string? SoChungTu { get; set; }

    public DateTime? NgayChungTu { get; set; }

    public long? Dhid { get; set; }

    public string? GhiChu { get; set; }

    public string? Invoice { get; set; }

    public int? SoKien { get; set; }

    public string? Dot { get; set; }

    public string? LoaiChungTu { get; set; }

    public string? Nam { get; set; }
}
