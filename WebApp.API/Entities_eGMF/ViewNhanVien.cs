using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class ViewNhanVien
{
    public long Eid { get; set; }

    public string? EmpNo { get; set; }

    public string? LastName { get; set; }

    public string? FirstName { get; set; }

    public string FullName { get; set; } = null!;

    public string? Mobile { get; set; }

    public string? Email { get; set; }

    public long? PhongBanId { get; set; }
}
