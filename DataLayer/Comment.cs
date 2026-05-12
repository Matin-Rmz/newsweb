using System;
using System.Collections.Generic;

namespace DataLayer;

public partial class Comment
{
    public int CommentId { get; set; }

    public string FullName { get; set; } = null!;

    public string? Email { get; set; }

    public string Text { get; set; } = null!;

    public int NewsId { get; set; }

    public virtual News News { get; set; } = null!;
}
