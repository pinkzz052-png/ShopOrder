using System.ComponentModel.DataAnnotations;

namespace ShopOrder.Models.DTOS;

public class CreateCategoryRequest
{
    [Required(ErrorMessage = "Category name is required.")]
    public string Name { get; set; } = string.Empty;
}