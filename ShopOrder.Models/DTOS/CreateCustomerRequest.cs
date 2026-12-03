using System.ComponentModel.DataAnnotations;

namespace ShopOrder.Models.DTOS;

public class CreateCustomerRequest
{
    [Required(ErrorMessage = "Full name is required.")]
    public string FullName { get; set; } = string.Empty;
    [Phone(ErrorMessage = "Invalid phone number.")]
    public string Phone { get; set; } = string.Empty;
    [EmailAddress(ErrorMessage = "Invalid email address.")]
    public string? Email { get; set; }
    [Required(ErrorMessage = "Address is required.")]
    public string? Address { get; set; }
}