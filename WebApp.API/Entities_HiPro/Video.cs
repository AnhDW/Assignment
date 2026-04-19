using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiPro;

public partial class Video
{
    public long Id { get; set; }

    public string? Name { get; set; }

    public string? TimePlay { get; set; }
}
