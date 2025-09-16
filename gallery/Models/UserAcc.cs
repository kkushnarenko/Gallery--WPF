using System;
using System.Collections.Generic;

namespace gallery.Models;

public partial class UserAcc
{
    public int Id { get; set; }

    public string Login { get; set; } = null!;

    public string Password { get; set; } = null!;

    public string Email { get; set; } = null!;

    public bool RoleUser { get; set; }

    public virtual ICollection<Ratingpicture> Ratingpictures { get; set; } = new List<Ratingpicture>();
}
