using System;
using System.Collections.Generic;

namespace gallery.Models;

public partial class Ratingpicture
{
    public int Id { get; set; }

    public int? IdPicture { get; set; }

    public int? IdUser { get; set; }

    public int Rating { get; set; }

    public virtual Picture? IdPictureNavigation { get; set; }

    public virtual UserAcc? IdUserNavigation { get; set; }
}
