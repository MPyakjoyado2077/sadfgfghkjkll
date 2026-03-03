namespace Domain.DTOs;
using Domain.Entities;
public class OrderCustom
{
    public int OrderId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public DateTime CreatedAt { get; set; }
}
