using System;
using System.Collections.Generic;

namespace DataLayer;

public partial class NewsGroup
{
    public int GroupId { get; set; }

    public string GroupName { get; set; } = null!;

    public virtual ICollection<SelectedNewsGroup> SelectedNewsGroups { get; set; } = new List<SelectedNewsGroup>();
}
