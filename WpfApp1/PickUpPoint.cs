using System;
using System.Collections.Generic;

namespace WpfApp1;

public partial class PickUpPoint
{
    public int Id { get; set; }

    public string? Address { get; set; }

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}
