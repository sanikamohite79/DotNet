using System.ComponentModel.DataAnnotations;
namespace CustomerOrder.Entities;
public class Customer
{
    // metadata attributes
    [Key]
    public int Id{get; set;}
    [Required]
    public string? Name {get; set;}
    public string? MobileNum {get; set;}
    public int Age {get; set;}
}