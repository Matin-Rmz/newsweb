using System;
using System.Collections.Generic;

namespace DataLayer;

public partial class SelectedNewsGroup
{
    public int SngId { get; set; }

    public int NewsId { get; set; }

    public int GroupId { get; set; }

    public virtual NewsGroup Group { get; set; } = null!;

    public virtual News News { get; set; } = null!;
}
