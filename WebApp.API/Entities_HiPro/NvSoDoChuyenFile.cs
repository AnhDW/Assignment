using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiPro;

public partial class NvSoDoChuyenFile
{
    public long Id { get; set; }

    public Guid? SoDoChuyen { get; set; }

    public byte[]? NoiDungFile { get; set; }

    public virtual NvSoDoChuyen? SoDoChuyenNavigation { get; set; }
}
