using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiPro;

public partial class SysModule
{
    public long Id { get; set; }

    public string Name { get; set; } = null!;

    public string? Caption { get; set; }

    public string? ImageUri { get; set; }

    public long? SysGroupModuleId { get; set; }

    public virtual ICollection<SysFunction> SysFunctions { get; set; } = new List<SysFunction>();

    public virtual SysGroupModule? SysGroupModule { get; set; }
}
