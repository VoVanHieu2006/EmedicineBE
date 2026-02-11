using System;
using System.Collections.Generic;

namespace EMedicineBE.Models;

public partial class Medicine
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string Manufacturer { get; set; } = null!;

    public decimal UnitPrice { get; set; }

    public decimal? Discount { get; set; }

    public int Quantity { get; set; }

    public DateTime? ExpDate { get; set; }

    public string? ImageUrl { get; set; }

    public int? Status { get; set; }

    public string Type { get; set; }

    public virtual ICollection<Cart> Carts { get; set; } = new List<Cart>();

    public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
}
