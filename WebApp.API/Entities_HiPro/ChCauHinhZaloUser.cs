using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiPro;

public partial class ChCauHinhZaloUser
{
    public int Id { get; set; }

    public string? UserId { get; set; }

    public string? ChucNang { get; set; }

    public string? TaiKhoan { get; set; }

    public string? TenZalo { get; set; }
}
