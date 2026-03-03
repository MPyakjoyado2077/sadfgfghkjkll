using Dapper;
using Domain.Entities;
using Infrastructure.DataContext;
using Infrastructure.Interfaces;
using Npgsql;

namespace Infrastructure.Services;

public class CustomerService : ICustomerService
{
    private readonly Context con = new();

    public async Task CreateCustomerAsync(Customer customer)
    {
        using var connection = con.GetConnection();
        try
        {
            var cmd = @$"Insert into customers (fullname) Values(@fullname)";
            int result = await connection.ExecuteAsync(cmd, customer);
            System.Console.WriteLine($"пользователь успешно добавлен");
        }
        catch (NpgsqlException ex)
        {
            System.Console.WriteLine($"Ошибка базы данных{ex.Message}");
        }
    }

    public async Task DeleteCustomerAsync(int id)
    {
        using var connection = con.GetConnection();
        try
    {
        var cmd = @$"delete from customers Where id=@id";
         await connection.ExecuteAsync(cmd ,new {id});
        System.Console.WriteLine("delete true");
    }
        
    catch (NpgsqlException ex)
    {
        
      System.Console.WriteLine($"do not delete customer {ex.Message}");;
    }
    }

    public async Task<List<Customer>> GetAllCustomerAsync()
    {
        using var connection = con.GetConnection();
        var cmd = @$"select * from customers";
        var results = await connection.QueryAsync<Customer>(cmd);
        return results.ToList();
    }

    public async Task<Customer> GetByIdCustomerAsync(int id)
    {
        using var connection = con.GetConnection();
        var cmd = @$"select * from customers Where id=@id";
        var results = await connection.QueryFirstOrDefaultAsync<Customer>(cmd);
        return results;
    }

    public async Task<int> UpdateCustomerAsync(Customer customer)
    {
        using var connection = con.GetConnection();
        var cmd = @$"update customers Set fullname=@fullname Where id=@id";
        int result = await connection.ExecuteAsync(cmd);
        return result;
    }
}
