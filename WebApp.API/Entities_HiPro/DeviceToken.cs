using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiPro;

public partial class DeviceToken
{
    public long Id { get; set; }

    public string JhiUser { get; set; } = null!;

    public string Device { get; set; } = null!;
}
