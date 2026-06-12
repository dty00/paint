using System;
using System.ComponentModel.DataAnnotations;

namespace PaintStore.Models;

public class PaintProduct
{

    // convention based primary key
    public int Id { get; set; }
    //[Key]
    //[DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    // public int Idd{get;set;}

    //软件开发中，数据的校验 validation，由哪些部门负责--->
    [MaxLength(50)]
    public string Name { get; set; }
    [Required]
    public decimal Price { get; set; }

    public PaintProduct(int id, string name, decimal price)
    {
        Id = id;
        Name = name;
        Price = price;
    }
}
