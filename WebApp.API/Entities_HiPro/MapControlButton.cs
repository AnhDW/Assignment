using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiPro;

public partial class MapControlButton
{
    public long Id { get; set; }

    public long? SourceButtonId { get; set; }

    public long? TargetButtonId { get; set; }

    public virtual NvButton? SourceButton { get; set; }

    public virtual NvButton? TargetButton { get; set; }
}
