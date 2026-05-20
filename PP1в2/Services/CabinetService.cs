using Npgsql;
using PP1b2.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PP1b2.Services;

public class CabinetService
{
    private readonly string _connectionString =
        "Host=localhost;Port=5432;Database=PP01;Username=postgres;Password=postgres1";

    private NpgsqlConnection GetConnection() => new(_connectionString);

    public async Task<List<Cabinet>> GetAllCabinetsAsync()
    {
        var list = new List<Cabinet>();

        using var conn = GetConnection();
        await conn.OpenAsync();

        var cmd = new NpgsqlCommand(
            "SELECT c.cabinetid, c.addressid, c.cabinetnumber, c.cabinetname,\r\n       a.addressid, a.fulladdress\r\nFROM cabinet c\r\nJOIN address a ON a.addressid = c.addressid\r\n",
            conn);

        using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            list.Add(new Cabinet
            {
                CabinetId = reader.GetInt32(0),
                AddressId = reader.GetInt32(1),
                CabinetNumber = reader.GetString(2),
                CabinetName = reader.GetString(3),
                Address = new Address
                {
                    AddressId = reader.GetInt32(4),
                    FullAddress = reader.GetString(5)
                }
            });
        }

        return list;
    }

    public async Task AddCabinetAsync(int addressId, string number, string name)
    {
        using var conn = GetConnection();
        await conn.OpenAsync();

        var cmd = new NpgsqlCommand(
            "INSERT INTO cabinet(addressid, cabinetnumber, cabinetname) VALUES (@a, @n, @c)",
            conn);

        cmd.Parameters.AddWithValue("a", addressId);
        cmd.Parameters.AddWithValue("n", number);
        cmd.Parameters.AddWithValue("c", name);

        await cmd.ExecuteNonQueryAsync();
    }

    public async Task UpdateCabinetAsync(int id, string number, string name)
    {
        using var conn = GetConnection();
        await conn.OpenAsync();

        var cmd = new NpgsqlCommand(
            "UPDATE cabinet SET cabinetnumber=@n, cabinetname=@c WHERE cabinetid=@id",
            conn);

        cmd.Parameters.AddWithValue("id", id);
        cmd.Parameters.AddWithValue("n", number);
        cmd.Parameters.AddWithValue("c", name);

        await cmd.ExecuteNonQueryAsync();
    }

    public async Task DeleteCabinetAsync(int id)
    {
        using var conn = GetConnection();
        await conn.OpenAsync();

        // Проверка: есть ли сотрудники в этом кабинете
        var checkCmd = new NpgsqlCommand(
            "SELECT COUNT(*) FROM employee WHERE cabinetid = @id",
            conn);

        checkCmd.Parameters.AddWithValue("id", id);

        var count = (long)await checkCmd.ExecuteScalarAsync();

        if (count > 0)
            throw new InvalidOperationException("Нельзя удалить кабинет, к которому привязаны сотрудники.");

        // Если сотрудников нет — удаляем
        var cmd = new NpgsqlCommand(
            "DELETE FROM cabinet WHERE cabinetid=@id",
            conn);

        cmd.Parameters.AddWithValue("id", id);

        await cmd.ExecuteNonQueryAsync();
    }

}
