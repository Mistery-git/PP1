using Npgsql;
using System;
using System.Threading.Tasks;

namespace PP1b2.Services;

public class AddressService
{
    private readonly string _connectionString =
        "Host=localhost;Port=5432;Database=PP01;Username=postgres;Password=postgres1";

    private NpgsqlConnection GetConnection() => new(_connectionString);

    public async Task AddAddressAsync(string address)
    {
        using var conn = GetConnection();
        await conn.OpenAsync();

        var cmd = new NpgsqlCommand(
            "INSERT INTO address(fulladdress) VALUES (@a)", conn);

        cmd.Parameters.AddWithValue("a", address);
        await cmd.ExecuteNonQueryAsync();
    }

    public async Task UpdateAddressAsync(int id, string address)
    {
        using var conn = GetConnection();
        await conn.OpenAsync();

        var cmd = new NpgsqlCommand(
            "UPDATE address SET fulladdress=@a WHERE addressid=@id", conn);

        cmd.Parameters.AddWithValue("id", id);
        cmd.Parameters.AddWithValue("a", address);
        await cmd.ExecuteNonQueryAsync();
    }

    public async Task DeleteAddressAsync(int id)
    {
        using var conn = GetConnection();
        await conn.OpenAsync();

        // 1. Проверка: есть ли кабинеты по этому адресу
        var checkCabinetsCmd = new NpgsqlCommand(
            "SELECT COUNT(*) FROM cabinet WHERE addressid = @id",
            conn);

        checkCabinetsCmd.Parameters.AddWithValue("id", id);

        var cabinetCount = (long)await checkCabinetsCmd.ExecuteScalarAsync();

        if (cabinetCount > 0)
            throw new InvalidOperationException("Нельзя удалить адрес, к которому привязаны кабинеты.");

        // 2. Проверка: есть ли сотрудники, привязанные к кабинетам этого адреса
        var checkEmployeesCmd = new NpgsqlCommand(
            @"SELECT COUNT(*) 
          FROM employee e
          JOIN cabinet c ON c.cabinetid = e.cabinetid
          WHERE c.addressid = @id",
            conn);

        checkEmployeesCmd.Parameters.AddWithValue("id", id);

        var employeeCount = (long)await checkEmployeesCmd.ExecuteScalarAsync();

        if (employeeCount > 0)
            throw new InvalidOperationException("Нельзя удалить адрес, к которому привязаны сотрудники.");

        // 3. Удаление адреса
        var cmd = new NpgsqlCommand(
            "DELETE FROM address WHERE addressid=@id",
            conn);

        cmd.Parameters.AddWithValue("id", id);

        await cmd.ExecuteNonQueryAsync();
    }


}
