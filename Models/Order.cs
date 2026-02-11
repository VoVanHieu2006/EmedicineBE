using System;
using System.Collections.Generic;

namespace EMedicineBE.Models;

public partial class Order
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public string OrderNo { get; set; } = null!;

    public decimal OrderTotal { get; set; }

    public string OrderStatus { get; set; } = null!;

    public DateTime? OrderDate { get; set; }

    public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

    public virtual User User { get; set; } = null!;
}
