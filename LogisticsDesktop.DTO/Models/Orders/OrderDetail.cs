namespace LogisticsDesktop.DTO.Models;

/// <summary>Một dòng hàng hóa được kê khai trong đơn vận chuyển.</summary>
public sealed class OrderDetail
{
    public int Id { get; set; }

    public int OrderId { get; set; }

    public string ProductName { get; set; } = string.Empty;

    public int Quantity { get; set; }

    public decimal UnitPrice { get; set; }

    public decimal LineTotal => Quantity * UnitPrice;
}
