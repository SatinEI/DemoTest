using System;
using System.Collections.Generic;

namespace WpfApp1;

public partial class Product
{
    public int Id { get; set; }

    public string? Article { get; set; }

    public string? Name { get; set; }

    public string? Unit { get; set; }

    public decimal? Price { get; set; }

    public int ProviderId { get; set; }

    public int ManufacturerId { get; set; }

    public int CategoryId { get; set; }

    public double? CurrentDiscount { get; set; }

    public double? Count { get; set; }

    public string? Description { get; set; }

    public string? PhotoPath { get; set; }

    public virtual ProductCategory Category { get; set; } = null!;

    public virtual Company Manufacturer { get; set; } = null!;

    public virtual ICollection<OrderProduct> OrderProducts { get; set; } = new List<OrderProduct>();

    public virtual Supplier Provider { get; set; } = null!;
}
