using System;
using System.Collections.Generic;

namespace WpfApp1;

public partial class Order
{
    public int OrderId { get; set; }

    public DateTime? OrderedDate { get; set; }

    public DateTime? DeliveryDate { get; set; }

    public int PickUpPointId { get; set; }

    public int UserId { get; set; }

    public double? DeliveryCode { get; set; }

    public int StatusId { get; set; }

    public virtual ICollection<OrderProduct> OrderProducts { get; set; } = new List<OrderProduct>();

    public virtual PickUpPoint PickUpPoint { get; set; } = null!;

    public virtual OrderStatus Status { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
