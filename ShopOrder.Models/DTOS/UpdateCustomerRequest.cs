using System.ComponentModel.DataAnnotations;

namespace ShopOrder.Models.DTOS;

public class UpdateCustomerRequest
{
    [Required(ErrorMessage = "Full name is required.")]
    public string FullName { get; set; } = string.Empty;
    [Required(ErrorMessage = "Phone number is required.")]
    [Phone(ErrorMessage = "Invalid phone number.")]
    public string Phone { get; set; } = string.Empty;
    [EmailAddress(ErrorMessage = "Invalid email address.")]
    public string? Email { get; set; }
    [StringLength(200, ErrorMessage = "Address cannot exceed 200 characters.")]
    public string? Address { get; set; }
}