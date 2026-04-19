using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiPro;

public partial class SysGroupModule
{
    public long Id { get; set; }

    public string Name { get; set; } = null!;

    public string? Caption { get; set; }

    public string? PrimaryImageUri { get; set; }

    public string? SecondaryImageUri { get; set; }

    public virtual ICollection<SysModule> SysModules { get; set; } = new List<SysModule>();
}
