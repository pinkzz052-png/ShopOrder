namespace ShopOrder.Models.Models;

public class OrderItem
{
    public int Id { get; set; }
    public int Order_Id { get; set; }
    public int Product_Id { get; set; }
    public int Quantity { get; set; }
    public decimal Unit_Price { get; set; }

    // Lấy từ JOIN để hiển thị
    public string? ProductName { get; set; }
}