using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class LibTenCotDuLieuFoxpro
{
    public int Id { get; set; }

    public string? TenFoxpro { get; set; }

    public string? TenEgmf { get; set; }
}
