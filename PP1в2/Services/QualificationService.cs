using Npgsql;
using System;
using System.Threading.Tasks;

namespace PP1b2.Services;

public class QualificationService
{
    private readonly string _connectionString =
        "Host=localhost;Port=5432;Database=PP01;Username=postgres;Password=postgres1";

    private NpgsqlConnection GetConnection() => new(_connectionString);

    public async Task AddQualificationAsync(string name, DateTime last, DateTime next)
    {
        using var conn = GetConnection();
        await conn.OpenAsync();

        var cmd = new NpgsqlCommand(
            "INSERT INTO qualification(qualificationname, lastqualifdate, nextqualifdate) " +
            "VALUES (@name, @l, @n)", conn);

        cmd.Parameters.AddWithValue("name", name);
        cmd.Parameters.AddWithValue("l", last);
        cmd.Parameters.AddWithValue("n", next);

        await cmd.ExecuteNonQueryAsync();
    }

    public async Task UpdateQualificationAsync(int id, string name, DateTime last, DateTime next)
    {
        using var conn = GetConnection();
        await conn.OpenAsync();

        var cmd = new NpgsqlCommand(
            "UPDATE qualification SET qualificationname=@name, lastqualifdate=@l, nextqualifdate=@n " +
            "WHERE qualificationid=@id", conn);

        cmd.Parameters.AddWithValue("id", id);
        cmd.Parameters.AddWithValue("name", name);
        cmd.Parameters.AddWithValue("l", last);
        cmd.Parameters.AddWithValue("n", next);

        await cmd.ExecuteNonQueryAsync();
    }

    public async Task DeleteQualificationAsync(int id)
    {
        using var conn = GetConnection();
        await conn.OpenAsync();

        // 1. Проверка: используется ли квалификация сотрудниками
        var checkCmd = new NpgsqlCommand(
            "SELECT COUNT(*) FROM employee WHERE qualificationid = @id",
            conn);

        checkCmd.Parameters.AddWithValue("id", id);

        var count = (long)await checkCmd.ExecuteScalarAsync();

        if (count > 0)
            throw new InvalidOperationException("Нельзя удалить квалификацию, которая используется сотрудниками.");

        // 2. Удаление квалификации
        var cmd = new NpgsqlCommand(
            "DELETE FROM qualification WHERE qualificationid=@id",
            conn);

        cmd.Parameters.AddWithValue("id", id);

        await cmd.ExecuteNonQueryAsync();
    }

}

