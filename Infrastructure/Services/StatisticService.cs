using Dapper;
using Domain.DTOs;
using Domain.Entities;
using Infrastructure.DataContext;
using Infrastructure.Interfaces;
using Npgsql;

public class StatisticService : IStatisticService
{
    private readonly Context con = new();

    public async Task<List<OrderCustom>> GetOrdCustomerAsync()
    {
        using var connection = con.GetConnection();
        var cmd =
            @$"select o.id,c.fullname,o.amount,o.createdat from orders o
join customers c on c.id=o.customerid
";
        var result = await connection.QueryAsync<OrderCustom>(cmd);
        return result.ToList();
    }

    public async Task<decimal> GetSumAmountOrders()
    {
        using var connection = con.GetConnection();
        var cmd = @$"select Sum(amount) from orders";
        decimal result = await connection.ExecuteAsync(cmd);
        return result;
    }

    public async Task<List<TopCustomer>> GetTop3Custom()
    {
        using var connection = con.GetConnection();
        var cmd =
            @$"select c.id c.fullname,Sum(o.amount) as amounttop from customers c
       Join orders o on o.customerid=c.id
       Group by c.id c.fullname
       Order by amounttop desc
       limit 3";
        var results = await connection.QueryAsync<TopCustomer>(cmd);
        return results.ToList();
    }
}
