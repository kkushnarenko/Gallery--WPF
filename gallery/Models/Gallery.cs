using System;
using System.Collections.Generic;

namespace gallery.Models;

public partial class Gallery
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string Address { get; set; } = null!;

    public string PhoneNumber { get; set; } = null!;

    public string Email { get; set; } = null!;
    public virtual ICollection<StorageOfPainting> StorageOfPaintings { get; set; } = new List<StorageOfPainting>();
}
