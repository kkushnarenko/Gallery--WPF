using System;
using System.Collections.Generic;

namespace gallery.Models;

public partial class Exhibition
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string Address { get; set; } = null!;

    public DateOnly DateStart { get; set; }

    public DateOnly DateFinish { get; set; }
    public virtual ICollection<Exposition> Expositions { get; set; } = new List<Exposition>();
}
