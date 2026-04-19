using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiPro;

public partial class SysFile
{
    public long Id { get; set; }

    public string? FileName { get; set; }

    public string? FileUri { get; set; }

    public string? FileExtension { get; set; }

    public long? Size { get; set; }

    public DateTime? UploadedAt { get; set; }
}
