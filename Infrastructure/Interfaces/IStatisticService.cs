namespace Infrastructure.Interfaces;

using Domain.DTOs;

public interface IStatisticService
{
    Task<List<OrderCustom>> GetOrdCustomerAsync();
    Task<decimal> GetSumAmountOrders();
    Task<List<TopCustomer>> GetTop3Custom();
}
