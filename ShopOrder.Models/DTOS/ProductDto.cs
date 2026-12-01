namespace ShopOrder.Models.DTOS;

public class ProductDto
{
    public int Id { get; set; }
    public int Category_Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int Stock_Quantity { get; set; }
    public bool Is_Active { get; set; }
    public DateTime Created_At { get; set; }
    public string Description { get; set; } = string.Empty;
}