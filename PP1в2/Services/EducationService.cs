using Npgsql;
using System;
using System.Threading.Tasks;

namespace PP1b2.Services;

public class EducationService
{
    private readonly string _connectionString =
        "Host=localhost;Port=5432;Database=PP01;Username=postgres;Password=postgres1";

    private NpgsqlConnection GetConnection() => new(_connectionString);

    public async Task AddEducationAsync(string name)
    {
        using var conn = GetConnection();
        await conn.OpenAsync();

        var cmd = new NpgsqlCommand(
            "INSERT INTO education(educationname) VALUES (@n)", conn);

        cmd.Parameters.AddWithValue("n", name);
        await cmd.ExecuteNonQueryAsync();
    }

    public async Task UpdateEducationAsync(int id, string name)
    {
        using var conn = GetConnection();
        await conn.OpenAsync();

        var cmd = new NpgsqlCommand(
            "UPDATE education SET educationname=@n WHERE educationid=@id", conn);

        cmd.Parameters.AddWithValue("id", id);
        cmd.Parameters.AddWithValue("n", name);
        await cmd.ExecuteNonQueryAsync();
    }

    public async Task DeleteEducationAsync(int id)
    {
        using var conn = GetConnection();
        await conn.OpenAsync();

        // 1. Проверка: используется ли образование сотрудниками
        var checkCmd = new NpgsqlCommand(
            "SELECT COUNT(*) FROM employee WHERE educationid = @id",
            conn);

        checkCmd.Parameters.AddWithValue("id", id);

        var count = (long)await checkCmd.ExecuteScalarAsync();

        if (count > 0)
            throw new InvalidOperationException("Нельзя удалить образование, которое используется сотрудниками.");

        // 2. Удаление образования
        var cmd = new NpgsqlCommand(
            "DELETE FROM education WHERE educationid=@id",
            conn);

        cmd.Parameters.AddWithValue("id", id);

        await cmd.ExecuteNonQueryAsync();
    }

}
