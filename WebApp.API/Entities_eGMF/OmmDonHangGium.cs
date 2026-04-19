using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class OmmDonHangGium
{
    public long DdhgiaId { get; set; }

    public long? Dhid { get; set; }

    public DateOnly? Thang { get; set; }

    public float? GiaBanNgoaiTe { get; set; }

    public string? TienTeBan { get; set; }

    public float? GiaXuong { get; set; }

    public string? TienTeXuong { get; set; }
}
