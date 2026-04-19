using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiPro;

public partial class JhiAuthority
{
    public string Name { get; set; } = null!;

    public virtual ICollection<JhiUser> Users { get; set; } = new List<JhiUser>();
}
