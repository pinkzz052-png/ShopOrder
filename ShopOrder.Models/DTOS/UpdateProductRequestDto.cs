using System.ComponentModel.DataAnnotations;

namespace ShopOrder.Models.DTOS;

public class UpdateProductRequestDto
{
    [Required(ErrorMessage = "Category ID is required.")]
    public int CategoryId { get; set; }
    [Required(ErrorMessage = "Product name is required.")]
    [StringLength(100, ErrorMessage = "Product name cannot exceed 100 characters.")]
    public string Name { get; set; } = string.Empty;
    [Required(ErrorMessage = "Price is required.")]
    public decimal Price { get; set; }
    [Required(ErrorMessage = "Stock quantity is required.")]    
    public int StockQuantity { get; set; }
}