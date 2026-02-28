using System;
using System.Data;
using Npgsql;

namespace Infrastructure.Context;

public class DataContext
{
   private const string connectionString = @"
   Host=localhost;Port=5432;Username=postgres;Database=crm_db;Password=18122006";
   public IDbConnection GetDbConnection()
    {
        return new NpgsqlConnection(connectionString);
    }
 
}
