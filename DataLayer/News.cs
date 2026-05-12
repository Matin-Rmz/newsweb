using System;
using System.Collections.Generic;

namespace DataLayer;

public partial class News
{
    public int NewsId { get; set; }

    public string NewsTitle { get; set; } = null!;

    public string ShortDescription { get; set; } = null!;

    public string Description { get; set; } = null!;

    public DateTime CreatDate { get; set; }

    public int View { get; set; }

    public bool IsSlider { get; set; }

    public string ImageName { get; set; }

    public virtual ICollection<Comment> Comments { get; set; } = new List<Comment>();

    public virtual ICollection<NewsTag> NewsTags { get; set; } = new List<NewsTag>();

    public virtual ICollection<SelectedNewsGroup> SelectedNewsGroups { get; set; } = new List<SelectedNewsGroup>();
}
