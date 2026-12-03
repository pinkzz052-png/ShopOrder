using System.ComponentModel.DataAnnotations;

namespace ShopOrder.Models.DTOS;

public class UpdateStatusOrderRequest
{
    [Required(ErrorMessage = "Status is required.")]
    public string Status { get; set; } = string.Empty;
}