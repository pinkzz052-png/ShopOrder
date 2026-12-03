using System.ComponentModel.DataAnnotations;

namespace ShopOrder.Models.DTOS;

public class CreateOrderItemRequest
{
    [Required(ErrorMessage = "Please select a product.")]
    public int ProductId { get; set; }
    [Required(ErrorMessage = "Quantity must be greater than 0.")]
    public int Quantity { get; set; }
}