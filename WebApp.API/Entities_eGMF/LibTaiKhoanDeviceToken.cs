using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class LibTaiKhoanDeviceToken
{
    public long Id { get; set; }

    public string? Username { get; set; }

    public string? DeviceToken { get; set; }
}
