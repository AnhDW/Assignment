using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiPro;

public partial class Device
{
    public long Id { get; set; }

    public string? Name { get; set; }

    public string? DevIds { get; set; }

    public string? StateTopic { get; set; }

    public string? LwtTopic { get; set; }

    public string? Sw { get; set; }

    public string? Module { get; set; }

    public string? RestartReason { get; set; }

    public DateTime? Time { get; set; }

    public string? Uptime { get; set; }

    public string? HostName { get; set; }

    public string? IpAddress { get; set; }

    public string? Lwt { get; set; }

    public virtual ICollection<NvButton> NvButtons { get; set; } = new List<NvButton>();
}
