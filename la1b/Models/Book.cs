using System;
using System.Collections.Generic;

namespace la1b.Models;

public partial class Book
{
    public int CodeBook { get; set; }

    public string? TitleBook { get; set; }

    public int? CodeAuthor { get; set; }

    public int? Pages { get; set; }

    public int? CodePublish { get; set; }
    public decimal? Cost { get; set; }

    public virtual Author? CodeAuthorNavigation { get; set; }

    public virtual PublishingHouse? CodePublishNavigation { get; set; }

    public virtual ICollection<Purchase> Purchases { get; set; } = new List<Purchase>();
}
