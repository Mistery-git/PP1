using System.Collections.Generic;
using System.Threading.Tasks;
using Npgsql;
using PP1b2.Models;

namespace PP1b2.Services;

public class ReferenceService
{
    private readonly string _connectionString =
        "Host=localhost;Port=5432;Database=PP01;Username=postgres;Password=postgres1";

    private NpgsqlConnection GetConnection() => new(_connectionString);

    public async Task<List<Department>> GetDepartmentsAsync()
    {
        var list = new List<Department>();

        using var conn = GetConnection();
        await conn.OpenAsync();

        var cmd = new NpgsqlCommand(
            "SELECT departmentid, departmentname FROM department ORDER BY departmentname",
            conn);

        using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            list.Add(new Department
            {
                DepartmentId = reader.GetInt32(0),
                DepartmentName = reader.GetString(1)
            });
        }

        return list;
    }

    public async Task<List<Education>> GetEducationsAsync()
    {
        var list = new List<Education>();

        using var conn = GetConnection();
        await conn.OpenAsync();

        var cmd = new NpgsqlCommand(
            "SELECT educationid, educationname FROM education ORDER BY educationname",
            conn);

        using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            list.Add(new Education
            {
                EducationId = reader.GetInt32(0),
                EducationName = reader.GetString(1)
            });
        }

        return list;
    }

    public async Task<List<Qualification>> GetQualificationsAsync()
    {
        var list = new List<Qualification>();

        using var conn = GetConnection();
        await conn.OpenAsync();

        var cmd = new NpgsqlCommand(
    "SELECT qualificationid, qualificationname, lastqualifdate, nextqualifdate FROM qualification",
    conn);


        using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            list.Add(new Qualification
            {
                QualificationId = reader.GetInt32(0),
                QualificationName = reader.GetString(1),
                LastQualifDate = reader.IsDBNull(2) ? null : reader.GetDateTime(2),
                NextQualifDate = reader.IsDBNull(3) ? null : reader.GetDateTime(3)
            });
        }


        return list;
    }

    public async Task<List<Address>> GetAddressesAsync()
    {
        var list = new List<Address>();

        using var conn = GetConnection();
        await conn.OpenAsync();

        var cmd = new NpgsqlCommand(
            "SELECT addressid, fulladdress FROM address ORDER BY fulladdress",
            conn);

        using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            list.Add(new Address
            {
                AddressId = reader.GetInt32(0),
                FullAddress = reader.GetString(1)
            });
        }

        return list;
    }

    public async Task<List<Cabinet>> GetCabinetsByAddressAsync(int addressId)
    {
        var list = new List<Cabinet>();

        using var conn = GetConnection();
        await conn.OpenAsync();

        var cmd = new NpgsqlCommand(
            @"SELECT cabinetid, addressid, cabinetnumber, cabinetname 
              FROM cabinet 
              WHERE addressid = @a
              ORDER BY cabinetnumber",
            conn);

        cmd.Parameters.AddWithValue("a", addressId);

        using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            list.Add(new Cabinet
            {
                CabinetId = reader.GetInt32(0),
                AddressId = reader.GetInt32(1),
                CabinetNumber = reader.GetString(2),
                CabinetName = reader.IsDBNull(3) ? string.Empty : reader.GetString(3)
            });
        }

        return list;
    }
    // Получить название отдела по ID
    public async Task<string?> GetDepartmentName(int? id)
    {
        if (id == null) return "";

        using var conn = GetConnection();
        await conn.OpenAsync();

        var cmd = new NpgsqlCommand(
            "SELECT departmentname FROM department WHERE departmentid=@id",
            conn);

        cmd.Parameters.AddWithValue("id", id);

        var result = await cmd.ExecuteScalarAsync();
        return result?.ToString();
    }

    // Получить название кабинета по ID
    public async Task<string?> GetCabinetName(int? id)
    {
        if (id == null) return "";

        using var conn = GetConnection();
        await conn.OpenAsync();

        var cmd = new NpgsqlCommand(
            "SELECT cabinetnumber FROM cabinet WHERE cabinetid=@id",
            conn);

        cmd.Parameters.AddWithValue("id", id);

        var result = await cmd.ExecuteScalarAsync();
        return result?.ToString();
    }

    // Получить название образования по ID
    public async Task<string?> GetEducationName(int? id)
    {
        if (id == null) return "";

        using var conn = GetConnection();
        await conn.OpenAsync();

        var cmd = new NpgsqlCommand(
            "SELECT educationname FROM education WHERE educationid=@id",
            conn);

        cmd.Parameters.AddWithValue("id", id);

        var result = await cmd.ExecuteScalarAsync();
        return result?.ToString();
    }

    // Получить название квалификации по ID
    public async Task<string?> GetQualificationName(int? id)
    {
        if (id == null) return "";

        using var conn = GetConnection();
        await conn.OpenAsync();

        var cmd = new NpgsqlCommand(
            "SELECT qualificationname FROM qualification WHERE qualificationid=@id",
            conn);

        cmd.Parameters.AddWithValue("id", id);

        var result = await cmd.ExecuteScalarAsync();
        return result?.ToString();
    }

    public async Task<string> GetAddressName(int? id)
    {
        if (id == null)
            return "";

        using var conn = GetConnection();
        await conn.OpenAsync();

        var cmd = new NpgsqlCommand(
            "SELECT fulladdress FROM address WHERE addressid=@id",
            conn);

        cmd.Parameters.AddWithValue("id", id);

        var result = await cmd.ExecuteScalarAsync();
        return result?.ToString() ?? "";
    }
    public async Task<string> GetEmployeeName(int? id)
    {
        if (id == null)
            return "";

        using var conn = GetConnection();
        await conn.OpenAsync();

        var cmd = new NpgsqlCommand(
            "SELECT fullname FROM employee WHERE employeeid=@id",
            conn);

        cmd.Parameters.AddWithValue("id", id);

        var result = await cmd.ExecuteScalarAsync();
        return result?.ToString() ?? "";
    }
    public async Task<string> GetEcpAccess(int employeeId)
    {
        using var conn = GetConnection();
        await conn.OpenAsync();

        var cmd = new NpgsqlCommand(
            "SELECT isgranted FROM ecpaccess WHERE employeeid=@id",
            conn);

        cmd.Parameters.AddWithValue("id", employeeId);

        var result = await cmd.ExecuteScalarAsync();

        if (result == null)
            return "Нет данных";

        bool granted = (bool)result;
        return granted ? "Да" : "Нет";
    }
    public async Task<string> GetPdnAccess(int employeeId)
    {
        using var conn = GetConnection();
        await conn.OpenAsync();

        var cmd = new NpgsqlCommand(
            "SELECT isgranted FROM pdnaccess WHERE employeeid=@id",
            conn);

        cmd.Parameters.AddWithValue("id", employeeId);

        var result = await cmd.ExecuteScalarAsync();

        if (result == null)
            return "Нет данных";

        bool granted = (bool)result;
        return granted ? "Да" : "Нет";
    }
    public async Task<string> GetSkziAccess(int employeeId)
    {
        using var conn = GetConnection();
        await conn.OpenAsync();

        var cmd = new NpgsqlCommand(
            "SELECT isgranted FROM skziaccess WHERE employeeid=@id",
            conn);

        cmd.Parameters.AddWithValue("id", employeeId);

        var result = await cmd.ExecuteScalarAsync();

        if (result == null)
            return "Нет данных";

        bool granted = (bool)result;
        return granted ? "Да" : "Нет";
    }

}
