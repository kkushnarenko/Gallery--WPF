using System;
using System.Collections.Generic;

namespace gallery.Models;

public partial class StorageOfPainting
{
    public int Id { get; set; }

    public int? GalleryId { get; set; }

    public int? PictureId { get; set; }

    public virtual Picture? Picture { get; set; }
}
