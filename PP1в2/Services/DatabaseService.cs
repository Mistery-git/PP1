using System;
using System.Collections.Generic;
using System.Text;
using Npgsql;
using System.Data;

namespace PP1b2.Services;

public class DatabaseService
{
    private readonly string _connectionString =
        "Host=localhost;Port=5432;Database=PP01;Username=postgres;Password=postgres1";

    public NpgsqlConnection GetConnection()
    {
        return new NpgsqlConnection(_connectionString);
    }
}

