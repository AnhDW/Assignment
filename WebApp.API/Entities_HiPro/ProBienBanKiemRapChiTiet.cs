using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiPro;

public partial class ProBienBanKiemRapChiTiet
{
    public long Id { get; set; }

    public long? IdBanKiemTraRap { get; set; }

    public long? IdThongSoDo { get; set; }

    public string? CodeThongSoDo { get; set; }

    public long? IdViTriDo { get; set; }

    public string? NameViTriDo { get; set; }

    public long? IdQuyCachDo { get; set; }

    public string? NameQuyCachDo { get; set; }

    public long? IdDungSaiMax { get; set; }

    public string? NameDungSaiMax { get; set; }

    public long? IdDungSaiMin { get; set; }

    public string? NameDungSaiMin { get; set; }

    public string? Size { get; set; }

    public string? ValueSize { get; set; }

    public string? ThongSoDoCoRut { get; set; }

    public int? Stt { get; set; }

    public string? ValueSizeInput { get; set; }

    public long? ThongSoDoSpSizeMasterId { get; set; }
}
