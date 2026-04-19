using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class ActiveChucNang
{
    public int Id { get; set; }

    public string? ChucNang { get; set; }

    public bool? Active { get; set; }
}
