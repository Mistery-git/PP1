using Npgsql;
using PP1b2.Models;
using System.Threading.Tasks;

namespace PP1b2.Services;

public class AccessService
{
    private readonly string _connectionString =
        "Host=localhost;Port=5432;Database=PP01;Username=postgres;Password=postgres1";

    private NpgsqlConnection GetConnection() => new(_connectionString);

    // -----------------------------
    // ЗАГРУЗКА ДОПУСКОВ СОТРУДНИКА
    // -----------------------------
    public async Task<EcpAccess?> GetEcpAsync(int employeeId)
    {
        using var conn = GetConnection();
        await conn.OpenAsync();

        var cmd = new NpgsqlCommand(
            "SELECT ecpid, employeeid, isgranted FROM ecpaccess WHERE employeeid=@e",
            conn);

        cmd.Parameters.AddWithValue("e", employeeId);

        using var reader = await cmd.ExecuteReaderAsync();
        if (!await reader.ReadAsync()) return null;

        return new EcpAccess
        {
            EcpId = reader.GetInt32(0),
            EmployeeId = reader.GetInt32(1),
            IsGranted = reader.GetBoolean(2)
        };
    }

    public async Task<PdnAccess?> GetPdnAsync(int employeeId)
    {
        using var conn = GetConnection();
        await conn.OpenAsync();

        var cmd = new NpgsqlCommand(
            "SELECT pdnid, employeeid, isgranted FROM pdnaccess WHERE employeeid=@e",
            conn);

        cmd.Parameters.AddWithValue("e", employeeId);

        using var reader = await cmd.ExecuteReaderAsync();
        if (!await reader.ReadAsync()) return null;

        return new PdnAccess
        {
            PdnId = reader.GetInt32(0),
            EmployeeId = reader.GetInt32(1),
            IsGranted = reader.GetBoolean(2)
        };
    }

    public async Task<SkiAccess?> GetSkiAsync(int employeeId)
    {
        using var conn = GetConnection();
        await conn.OpenAsync();

        var cmd = new NpgsqlCommand(
            "SELECT skziid, employeeid, isgranted FROM skziaccess WHERE employeeid=@e",
            conn);

        cmd.Parameters.AddWithValue("e", employeeId);

        using var reader = await cmd.ExecuteReaderAsync();
        if (!await reader.ReadAsync()) return null;

        return new SkiAccess
        {
            SkiId = reader.GetInt32(0),
            EmployeeId = reader.GetInt32(1),
            IsGranted = reader.GetBoolean(2)
        };
    }

    // -----------------------------
    // СОХРАНЕНИЕ ДОПУСКОВ
    // -----------------------------
    public async Task SaveEcpAsync(int employeeId, bool granted)
    {
        using var conn = GetConnection();
        await conn.OpenAsync();

        // Проверяем, есть ли запись
        var existsCmd = new NpgsqlCommand(
            "SELECT COUNT(*) FROM ecpaccess WHERE employeeid=@e", conn);
        existsCmd.Parameters.AddWithValue("e", employeeId);

        long count = (long)await existsCmd.ExecuteScalarAsync();

        if (count == 0)
        {
            // INSERT
            var insert = new NpgsqlCommand(
                "INSERT INTO ecpaccess(employeeid, isgranted) VALUES (@e, @g)", conn);
            insert.Parameters.AddWithValue("e", employeeId);
            insert.Parameters.AddWithValue("g", granted);
            await insert.ExecuteNonQueryAsync();
        }
        else
        {
            // UPDATE
            var update = new NpgsqlCommand(
                "UPDATE ecpaccess SET isgranted=@g WHERE employeeid=@e", conn);
            update.Parameters.AddWithValue("e", employeeId);
            update.Parameters.AddWithValue("g", granted);
            await update.ExecuteNonQueryAsync();
        }
    }

    public async Task SavePdnAsync(int employeeId, bool granted)
    {
        using var conn = GetConnection();
        await conn.OpenAsync();

        var existsCmd = new NpgsqlCommand(
            "SELECT COUNT(*) FROM pdnaccess WHERE employeeid=@e", conn);
        existsCmd.Parameters.AddWithValue("e", employeeId);

        long count = (long)await existsCmd.ExecuteScalarAsync();

        if (count == 0)
        {
            var insert = new NpgsqlCommand(
                "INSERT INTO pdnaccess(employeeid, isgranted) VALUES (@e, @g)", conn);
            insert.Parameters.AddWithValue("e", employeeId);
            insert.Parameters.AddWithValue("g", granted);
            await insert.ExecuteNonQueryAsync();
        }
        else
        {
            var update = new NpgsqlCommand(
                "UPDATE pdnaccess SET isgranted=@g WHERE employeeid=@e", conn);
            update.Parameters.AddWithValue("e", employeeId);
            update.Parameters.AddWithValue("g", granted);
            await update.ExecuteNonQueryAsync();
        }
    }

    public async Task SaveSkiAsync(int employeeId, bool granted)
    {
        using var conn = GetConnection();
        await conn.OpenAsync();

        var existsCmd = new NpgsqlCommand(
            "SELECT COUNT(*) FROM skziaccess WHERE employeeid=@e", conn);
        existsCmd.Parameters.AddWithValue("e", employeeId);

        long count = (long)await existsCmd.ExecuteScalarAsync();

        if (count == 0)
        {
            var insert = new NpgsqlCommand(
                "INSERT INTO skziaccess(employeeid, isgranted) VALUES (@e, @g)", conn);
            insert.Parameters.AddWithValue("e", employeeId);
            insert.Parameters.AddWithValue("g", granted);
            await insert.ExecuteNonQueryAsync();
        }
        else
        {
            var update = new NpgsqlCommand(
                "UPDATE skziaccess SET isgranted=@g WHERE employeeid=@e", conn);
            update.Parameters.AddWithValue("e", employeeId);
            update.Parameters.AddWithValue("g", granted);
            await update.ExecuteNonQueryAsync();
        }
    }
}
