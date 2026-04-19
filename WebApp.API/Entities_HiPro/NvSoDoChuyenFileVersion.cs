using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiPro;

public partial class NvSoDoChuyenFileVersion
{
    public long Id { get; set; }

    public Guid? SoDoChuyen { get; set; }

    public byte[]? NoiDungFile { get; set; }

    public int? Version { get; set; }

    public DateTime? NgayBanHanh { get; set; }

    public Guid? QuiTrinh { get; set; }

    public Guid? Chuyen { get; set; }
}
