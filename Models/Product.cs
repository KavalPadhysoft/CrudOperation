using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace CrudOperation.Models;

public class Product
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    public string Name { get; set; } = "";

    [Precision(18, 2)]
    public decimal Price { get; set; }
}