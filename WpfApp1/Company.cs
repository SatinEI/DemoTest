using System;
using System.Collections.Generic;

namespace WpfApp1;

public partial class Company
{
    public int Id { get; set; }

    public string? Name { get; set; }

    public virtual ICollection<Product> ProductManufacturers { get; set; } = new List<Product>();

}

public sealed class Supplier
{
    public int Id { get; set; }

    public string? Name { get; set; }
}
