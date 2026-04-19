using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiPro;

public partial class LogThongSoDo
{
    public long Id { get; set; }

    public long? IdThongSo { get; set; }

    public string? Code { get; set; }

    public DateTime? NgayXoa { get; set; }
}
