using System;
using System.Collections.Generic;

namespace DataLayer;

public partial class NewsTag
{
    public int TagId { get; set; }

    public string Tag { get; set; } = null!;

    public int NewsId { get; set; }

    public virtual News News { get; set; } = null!;
}
