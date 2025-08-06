using System;
using System.Collections.Generic;

namespace bai2_lab7.Models;

public partial class Product
{
    public long ProductId { get; set; }

    public string Name { get; set; } = null!;

    public string? Category { get; set; }

    public decimal UnitPrice { get; set; }

    public long AvailableQuantity { get; set; }

    public DateTime CreatedDate { get; set; }

    public string? ImagePath { get; set; }

    public string? Brand { get; set; }

    public string? Description { get; set; }

    public double Rating { get; set; }

    public decimal? DiscountPrice { get; set; }
}
