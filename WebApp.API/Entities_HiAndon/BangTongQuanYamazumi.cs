using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiAndon;

public partial class BangTongQuanYamazumi
{
    public int Id { get; set; }

    public long? TramId { get; set; }

    public string? TenTram { get; set; }

    public int? Stt { get; set; }

    public int? TtgtkMucTieu { get; set; }

    public int? TtgtkThucHien { get; set; }
}
