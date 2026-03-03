namespace Infrastructure.Services;

using Dapper;
using Domain.Entities;
using Infrastructure.DataContext;
using Infrastructure.Interfaces;
using Npgsql;

public class OrderService
{
    private readonly Context con = new();

    public async Task CreateOrderAsync(Order order)
    {
        using var connection = con.GetConnection();

        try
        {
            var cmd = @$"Insert into Orders (customerid,amount,createdat) Values(@customerid,@amount,@createdat)";
            int result = await connection.ExecuteAsync(cmd, order);
            System.Console.WriteLine($"заказ успешно добавлен");
        }
        catch (NpgsqlException ex)
        {
            System.Console.WriteLine($"Ошибка базы данных{ex.Message}");
        }
    }

    public async Task DeleteOrderAsync(int id)
    {
        using var connection = con.GetConnection();
        try
        {
            var cmd = @$"delete from orders Where id=@id";
            await connection.ExecuteAsync(cmd, new { id });
            System.Console.WriteLine("delete true");
        }
        catch (NpgsqlException ex)
        {
            System.Console.WriteLine($"delete not succes{ex.Message}");
        }
    }

    public async Task<List<Order>> GetAllOrderAsync()
    {
        using var connection = con.GetConnection();
        var cmd = @$"select * from orders";
        var results = await connection.QueryAsync<Order>(cmd);
        return results.ToList();
    }

    public async Task<Order> GetByIdOrderAsync(int id)
    {
        using var connection = con.GetConnection();
        var cmd = @$"select * from orders Where id=@id";
        var results = await connection.QueryFirstOrDefaultAsync<Order>(cmd);
        return results;
    }

    public async Task<int> UpdateOrderAsync(Order order)
    {
        using var connection = con.GetConnection();
        var cmd = @$"update orders Set customerid=@customerid,amount=@amount,createdat=@createdat Where id=@id";
        int result = await connection.ExecuteAsync(cmd);
        return result;
    }
}
