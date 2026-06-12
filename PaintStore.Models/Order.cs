using System;

namespace PaintStore.Models;

public class Order
{
    public int Id { get; set; }
    public List<PaintProduct> PaintProducts {get; set;}

    public DateTime CreatedAt { get; set; }
    // Total proce should be a auto computed value
    public decimal TotalPrice
    {
        get => PaintProducts.Sum(p=>p.Price);
        
    } 
    public Order(int id, List<PaintProduct> paintProducts)
    {
        Id = id;
        PaintProducts = paintProducts;
        CreatedAt = DateTime.Now;
    }
}
