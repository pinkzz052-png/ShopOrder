using System.ComponentModel.DataAnnotations;

namespace ShopOrder.Models.DTOS;

public class CreateProductRequestDto
{
    [Range(1, int.MaxValue)] public int Category_Id { get; set; }

    [Required] [StringLength(150)] public string Name { get; set; } = string.Empty;

    [Range(0, 1_000_000_000)] public decimal Price { get; set; }

    [Range(0, int.MaxValue)] public int Stock_Quantity { get; set; }
    public string Description { get; set; } = "";
}