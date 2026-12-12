using System.ComponentModel.DataAnnotations;

namespace ProductsApi.Models;

public class Product
{
    public int Id {get;set;}

    [Required]
    [MaxLength(100)]
    public string Name {get;set;} = string.Empty;

    [Range(0.01,1000000)]
    public decimal Price {get;set;}

    public int Stock {get;set;}
}