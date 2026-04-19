using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiPro;

public partial class GroupTopic
{
    public long Id { get; set; }

    public string? Name { get; set; }

    public string? TopicType { get; set; }

    public string? Type { get; set; }
}
