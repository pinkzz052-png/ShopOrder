namespace ShopOrder.Models.Models;

public class Order
{
    public int Id { get; set; }
    public int Customer_Id { get; set; }
    public DateTime Order_Date { get; set; }
    public string Status { get; set; } = "Pending";
    public decimal Total_Amount { get; set; }
    public string? Note { get; set; }

    // Không phải cột của bảng Orders: lấy từ JOIN để hiển thị
    public string? Customer_Name { get; set; }

    // Các dòng hàng của đơn (bảng OrderItems)
    public List<OrderItem> Items { get; set; } = new();
}