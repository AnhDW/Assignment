using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiPro;

public partial class ChCauHinhZalo
{
    public long Id { get; set; }

    public string? AccessToken { get; set; }

    public string? RefreshToken { get; set; }

    public string? ZaloOa { get; set; }

    public string? SecretKey { get; set; }

    public long? AppId { get; set; }

    public DateTime? ExpireTime { get; set; }
}
