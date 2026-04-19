using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiAndon;

public partial class AndonBoxDatum
{
    public long Id { get; set; }

    public int? BoxId { get; set; }

    public int? BoxValue { get; set; }

    public string? BoxType { get; set; }

    public DateTime? BoxDate { get; set; }
}
