using System;
using System.Collections.Generic;

namespace gallery.Models;

public partial class Picture
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string Author { get; set; } = null!;

    public string? Description { get; set; }

    public string FilePath { get; set; } = null!;

    public virtual ICollection<Ratingpicture> Ratingpictures { get; set; } = new List<Ratingpicture>();

    public virtual ICollection<StorageOfPainting> StorageOfPaintings { get; set; } = new List<StorageOfPainting>();

    public virtual ICollection<Exposition> Expositions { get; set; } = new List<Exposition>();
    public virtual ICollection<Favorite> Favorites { get; set; } = new List<Favorite>();
}
