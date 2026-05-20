using Npgsql;
using System;
using System.Threading.Tasks;

namespace PP1b2.Services;

public class DepartmentService
{
    private readonly string _connectionString =
        "Host=localhost;Port=5432;Database=PP01;Username=postgres;Password=postgres1";

    private NpgsqlConnection GetConnection() => new(_connectionString);

    public async Task AddDepartmentAsync(string name)
    {
        using var conn = GetConnection();
        await conn.OpenAsync();

        var cmd = new NpgsqlCommand(
            "INSERT INTO department(departmentname) VALUES (@n)", conn);

        cmd.Parameters.AddWithValue("n", name);
        await cmd.ExecuteNonQueryAsync();
    }

    public async Task UpdateDepartmentAsync(int id, string name)
    {
        using var conn = GetConnection();
        await conn.OpenAsync();

        var cmd = new NpgsqlCommand(
            "UPDATE department SET departmentname=@n WHERE departmentid=@id", conn);

        cmd.Parameters.AddWithValue("id", id);
        cmd.Parameters.AddWithValue("n", name);
        await cmd.ExecuteNonQueryAsync();
    }

    public async Task DeleteDepartmentAsync(int id)
    {
        using var conn = GetConnection();
        await conn.OpenAsync();

        // 1. Проверка: используется ли отдел сотрудниками
        var checkCmd = new NpgsqlCommand(
            "SELECT COUNT(*) FROM employee WHERE departmentid = @id",
            conn);

        checkCmd.Parameters.AddWithValue("id", id);

        var count = (long)await checkCmd.ExecuteScalarAsync();

        if (count > 0)
            throw new InvalidOperationException("Нельзя удалить отдел, который используется сотрудниками.");

        // 2. Удаление отдела
        var cmd = new NpgsqlCommand(
            "DELETE FROM department WHERE departmentid=@id",
            conn);

        cmd.Parameters.AddWithValue("id", id);

        await cmd.ExecuteNonQueryAsync();
    }

}
