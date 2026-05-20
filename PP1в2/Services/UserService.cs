using Npgsql;
using PP1b2.Models;
using System.Threading.Tasks;
using BCrypt.Net;

namespace PP1b2.Services;

public class UserService
{
    private readonly string _connectionString =
        "Host=localhost;Port=5432;Database=PP01;Username=postgres;Password=postgres1";

    private NpgsqlConnection GetConnection() => new(_connectionString);

    // Получить user по employeeId
    public async Task<UserAccount?> GetUserByEmployeeIdAsync(int employeeId)
    {
        using var conn = GetConnection();
        await conn.OpenAsync();

        var cmd = new NpgsqlCommand(@"
            SELECT userid, employeeid, login, passwordhash, role, isactive
            FROM useraccount
            WHERE employeeid = @e", conn);

        cmd.Parameters.AddWithValue("e", employeeId);

        using var reader = await cmd.ExecuteReaderAsync();

        if (!await reader.ReadAsync())
            return null;

        return new UserAccount
        {
            UserId = reader.GetInt32(0),
            EmployeeId = reader.GetInt32(1),
            Login = reader.GetString(2),
            PasswordHash = reader.GetString(3),
            Role = reader.GetString(4),
            IsActive = reader.GetBoolean(5)
        };
    }

    // Добавить нового user
    public async Task AddUserAsync(UserAccount user)
    {
        using var conn = GetConnection();
        await conn.OpenAsync();

        var cmd = new NpgsqlCommand(@"
            INSERT INTO useraccount(employeeid, login, passwordhash, role, isactive)
            VALUES (@e, @l, @p, @r, @a)", conn);

        cmd.Parameters.AddWithValue("e", user.EmployeeId);
        cmd.Parameters.AddWithValue("l", user.Login);
        cmd.Parameters.AddWithValue("p", BCrypt.Net.BCrypt.HashPassword(user.PasswordHash));

        cmd.Parameters.AddWithValue("r", user.Role);
        cmd.Parameters.AddWithValue("a", user.IsActive);

        await cmd.ExecuteNonQueryAsync();
    }

    // Обновить user
    public async Task UpdateUserAsync(UserAccount user)
    {
        using var conn = GetConnection();
        await conn.OpenAsync();

        var cmd = new NpgsqlCommand(@"
            UPDATE useraccount SET
                login=@l, passwordhash=@p, role=@r, isactive=@a
            WHERE employeeid=@e", conn);

        cmd.Parameters.AddWithValue("e", user.EmployeeId);
        cmd.Parameters.AddWithValue("l", user.Login);
        cmd.Parameters.AddWithValue("p", BCrypt.Net.BCrypt.HashPassword(user.PasswordHash));
        cmd.Parameters.AddWithValue("r", user.Role);
        cmd.Parameters.AddWithValue("a", user.IsActive);

        await cmd.ExecuteNonQueryAsync();
    }

    // Удалить user
    public async Task DeleteUserAsync(int employeeId)
    {
        using var conn = GetConnection();
        await conn.OpenAsync();

        var cmd = new NpgsqlCommand(
            "DELETE FROM useraccount WHERE employeeid=@e", conn);

        cmd.Parameters.AddWithValue("e", employeeId);

        await cmd.ExecuteNonQueryAsync();
    }

    // Проверить, существует ли user
    public async Task<bool> UserExistsAsync(int employeeId)
    {
        using var conn = GetConnection();
        await conn.OpenAsync();

        var cmd = new NpgsqlCommand(
            "SELECT COUNT(*) FROM useraccount WHERE employeeid=@e", conn);

        cmd.Parameters.AddWithValue("e", employeeId);

        long count = (long)await cmd.ExecuteScalarAsync();
        return count > 0;
    }
    public async Task<UserAccount?> GetUserByLoginAsync(string login)
    {
        using var conn = GetConnection();
        await conn.OpenAsync();

        var cmd = new NpgsqlCommand(@"
        SELECT userid, employeeid, login, passwordhash, role, isactive
        FROM useraccount
        WHERE login = @l", conn);

        cmd.Parameters.AddWithValue("l", login);

        using var reader = await cmd.ExecuteReaderAsync();

        if (!await reader.ReadAsync())
            return null;

        return new UserAccount
        {
            UserId = reader.GetInt32(0),
            EmployeeId = reader.GetInt32(1),
            Login = reader.GetString(2),
            PasswordHash = reader.GetString(3),
            Role = reader.GetString(4),
            IsActive = reader.GetBoolean(5)
        };
    }


}
