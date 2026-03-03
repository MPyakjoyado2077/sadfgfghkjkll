using System.Data;
using Npgsql;

namespace Infrastructure.DataContext;

public class Context
{
    private readonly string conect =
        @$"Host=localhost; Port=5432; Username=postgres; Database=exam2adonet; Password=12345";

    public IDbConnection GetConnection()
    {
        var con = new NpgsqlConnection(conect);
        con.Open();
        return con;
    }
}
