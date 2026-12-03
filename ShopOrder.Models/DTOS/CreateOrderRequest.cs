using System.ComponentModel.DataAnnotations;

namespace ShopOrder.Models.DTOS;

public class CreateOrderRequest
{
    [Required(ErrorMessage = "You need to be signed in to create an order.")]
    public int CustomerId { get; set; }
    public string? Note { get; set; }
    
    [Required(ErrorMessage = "At least one order item is required.")]
    [MinLength(1, ErrorMessage = "At least one order item is required.")]
    public List<CreateOrderItemRequest> Items { get; set; } = new();
}