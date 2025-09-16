using System;
using System.Collections.Generic;

namespace gallery.Models;

public partial class Exposition
{
    public int Id { get; set; }

    public int? PictureId { get; set; }

    public int? ExhibitionId { get; set; }

    public virtual Picture Pictures { get; set; }
}
