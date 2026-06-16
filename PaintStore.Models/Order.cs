using System;

namespace PaintStore.Models;

public class Order
{
    public int Id { get; set; }

    // Order to PaintProduct 1:N
    //EF will apply relation based on list
    public List<PaintProduct> PaintProducts {get; set;}


    // Order to User N:1
    
    public User User { get; set; }
    public int UserId { get; set; }

    public DateTime CreatedAt { get; set; }
    // Total proce should be a auto computed value
    public decimal TotalPrice
    {
        get => PaintProducts.Sum(p=>p.Price);
        
    } 
    public Order()
    {
        PaintProducts = new List<PaintProduct>();
        CreatedAt = DateTime.Now;
    }
}
