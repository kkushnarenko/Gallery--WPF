using System;
using System.Collections.Generic;

namespace gallery.Models;

public partial class Favorite
{
    public int Id { get; set; }

    public int? UserId { get; set; }

    public int? PictureId { get; set; }

    public virtual Picture Pictures { get; set; }
}
