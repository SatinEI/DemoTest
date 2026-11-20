using System;
using System.Collections.Generic;

namespace WpfApp1;

public partial class OrderProduct
{
    public int OrderId { get; set; }

    public int ProductId { get; set; }

    public double? Count { get; set; }

    public virtual Product Product { get; set; } = null!;

    public virtual Order Order { get; set; } = null!;
}
