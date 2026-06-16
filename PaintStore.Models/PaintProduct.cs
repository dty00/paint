using System;
using System.ComponentModel.DataAnnotations;

namespace PaintStore.Models;

public class PaintProduct
{
    public int Id { get; set; }

    [MaxLength(50)]
    public string Name { get; set; }

    [Required]
    public decimal Price { get; set; }

    // PaintProduct ----- Order N:1
    // We are setting 1:N to order relationship

    //Many to many relation
    //SQL ----- Joint Table ----- 不是源生支持多对多关系，
    // User --- Order ---  xxx Table  User -- XXX table 1:N, Order -- XXX table 1:N


    // Navigation property
    // public List<Order> Orders { get; set; }
    public List<Order> Orders { get; set; } = [];

    // // Convention based FK
    // public int OrderId { get; set; }

    
    public PaintProduct( string name, decimal price)
    {
        Name = name;
        Price = price;
    }
}
