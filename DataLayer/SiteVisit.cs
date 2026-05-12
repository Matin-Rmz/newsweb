using System;
using System.Collections.Generic;

namespace DataLayer;

public partial class SiteVisit
{
    public int VisitId { get; set; }

    public string Ip { get; set; } = null!;

    public DateTime Date { get; set; }
}
