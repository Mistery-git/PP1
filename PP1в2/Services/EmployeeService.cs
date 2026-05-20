using Npgsql;
using PP1b2.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Threading.Tasks;

namespace PP1b2.Services;

public class EmployeeService
{
    private readonly string _connectionString =
        "Host=localhost;Port=5432;Database=PP01;Username=postgres;Password=postgres1";

    private NpgsqlConnection GetConnection() => new(_connectionString);

    private readonly ReferenceService _referenceService;

    public EmployeeService()
    {

        _referenceService = new ReferenceService();
    }


    // Загрузка всех сотрудников (краткая информация)
    public async Task<List<Employee>> GetAllEmployeesAsync()
    {
        var list = new List<Employee>();



        using var conn = GetConnection();
        await conn.OpenAsync();

        var cmd = new NpgsqlCommand(@"
            SELECT employeeid, fullname, birthdate, hiredate, gender,
                   departmentid, position, educationid, qualificationid,
                   workschedule, supervisorid, initialexperience,
                    addressid, cabinetid
            FROM employee
            ORDER BY fullname", conn);

        using var reader = await cmd.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            var emp = new Employee
            {
                EmployeeId = reader.GetInt32(0),
                FullName = reader.GetString(1),
                BirthDate = reader.IsDBNull(2) ? null : reader.GetDateTime(2),
                HireDate = reader.IsDBNull(3) ? null : reader.GetDateTime(3),
                Gender = reader.IsDBNull(4) ? "" : reader.GetString(4),
                DepartmentId = reader.IsDBNull(5) ? null : reader.GetInt32(5),
                Position = reader.IsDBNull(6) ? "" : reader.GetString(6),
                EducationId = reader.IsDBNull(7) ? null : reader.GetInt32(7),
                QualificationId = reader.IsDBNull(8) ? null : reader.GetInt32(8),
                WorkSchedule = reader.IsDBNull(9) ? "" : reader.GetString(9),
                SupervisorId = reader.IsDBNull(10) ? null : reader.GetInt32(10),
                InitialExperience = reader.IsDBNull(11) ? null : reader.GetInt32(11),               
                AddressId = reader.IsDBNull(12) ? null : reader.GetInt32(12),
                CabinetId = reader.IsDBNull(13) ? null : reader.GetInt32(13)
            };

            // ⭐ ДОБАВЛЯЕМ ЭТО ЗДЕСЬ
            emp.DepartmentName = emp.DepartmentId == null ? "" : await _referenceService.GetDepartmentName(emp.DepartmentId);
            emp.CabinetName = emp.CabinetId == null ? "" : await _referenceService.GetCabinetName(emp.CabinetId);
            emp.EducationName = emp.EducationId == null ? "" : await _referenceService.GetEducationName(emp.EducationId);
            emp.QualificationName = emp.QualificationId == null ? "" : await _referenceService.GetQualificationName(emp.QualificationId);
            emp.AddressName = emp.AddressId == null ? "" : await _referenceService.GetAddressName(emp.AddressId);
            emp.SupervisorName = emp.SupervisorId == null ? "" : await _referenceService.GetEmployeeName(emp.SupervisorId);
            emp.EcpAccess = await _referenceService.GetEcpAccess(emp.EmployeeId);
            emp.PdnAccess = await _referenceService.GetPdnAccess(emp.EmployeeId);
            emp.SkziAccess = await _referenceService.GetSkziAccess(emp.EmployeeId);


            list.Add(emp);
        }


        return list;
    }

    // Загрузка одного сотрудника по ID
    public async Task<Employee?> GetEmployeeByIdAsync(int id)
    {
        using var conn = GetConnection();
        await conn.OpenAsync();

        var cmd = new NpgsqlCommand(@"
            SELECT employeeid, fullname, birthdate, hiredate, gender,
       departmentid, position, educationid, qualificationid,
       workschedule, supervisorid, initialexperience,
       addressid, cabinetid
FROM employee
WHERE employeeid = @id
", conn);

        cmd.Parameters.AddWithValue("id", id);

        using var reader = await cmd.ExecuteReaderAsync();

        if (!await reader.ReadAsync())
            return null;

        return new Employee
        {
            EmployeeId = reader.GetInt32(0),
            FullName = reader.GetString(1),
            BirthDate = reader.IsDBNull(2) ? null : reader.GetDateTime(2),
            HireDate = reader.IsDBNull(3) ? null : reader.GetDateTime(3),
            Gender = reader.IsDBNull(4) ? "" : reader.GetString(4),
            DepartmentId = reader.IsDBNull(5) ? null : reader.GetInt32(5),
            Position = reader.IsDBNull(6) ? "" : reader.GetString(6),
            EducationId = reader.IsDBNull(7) ? null : reader.GetInt32(7),
            QualificationId = reader.IsDBNull(8) ? null : reader.GetInt32(8),
            WorkSchedule = reader.IsDBNull(9) ? "" : reader.GetString(9),
            SupervisorId = reader.IsDBNull(10) ? null : reader.GetInt32(10),
            InitialExperience = reader.IsDBNull(11) ? null : reader.GetInt32(11),
            AddressId = reader.IsDBNull(12) ? null : reader.GetInt32(12),
            CabinetId = reader.IsDBNull(13) ? null : reader.GetInt32(13)
        };
    }

    // Добавление нового сотрудника
    public async Task AddEmployeeAsync(Employee e)
    {
        using var conn = GetConnection();
        await conn.OpenAsync();

        var cmd = new NpgsqlCommand(@"
        INSERT INTO employee(
            fullname, birthdate, hiredate, gender,
            departmentid, position, educationid, qualificationid,
            workschedule, supervisorid, initialexperience,
            addressid, cabinetid
        )
        VALUES (
            @f, @b, @h, @g,
            @d, @p, @e, @q,
            @w, @s, @i,
            @a, @cab
        )", conn);

        cmd.Parameters.AddWithValue("f", e.FullName);
        cmd.Parameters.AddWithValue("b", (object?)e.BirthDate ?? DBNull.Value);
        cmd.Parameters.AddWithValue("h", (object?)e.HireDate ?? DBNull.Value);
        cmd.Parameters.AddWithValue("g", e.Gender ?? "");
        cmd.Parameters.AddWithValue("d", (object?)e.DepartmentId ?? DBNull.Value);
        cmd.Parameters.AddWithValue("p", e.Position ?? "");
        cmd.Parameters.AddWithValue("e", (object?)e.EducationId ?? DBNull.Value);
        cmd.Parameters.AddWithValue("q", (object?)e.QualificationId ?? DBNull.Value);
        cmd.Parameters.AddWithValue("w", e.WorkSchedule ?? "");
        cmd.Parameters.AddWithValue("s", (object?)e.SupervisorId ?? DBNull.Value);
        cmd.Parameters.AddWithValue("i", (object?)e.InitialExperience ?? DBNull.Value);
        cmd.Parameters.AddWithValue("a", (object?)e.AddressId ?? DBNull.Value);
        cmd.Parameters.AddWithValue("cab", (object?)e.CabinetId ?? DBNull.Value);

        await cmd.ExecuteNonQueryAsync();
    }


    // Обновление сотрудника
    public async Task UpdateEmployeeAsync(Employee e)
    {
        using var conn = GetConnection();
        await conn.OpenAsync();

        var cmd = new NpgsqlCommand(@"
            UPDATE employee SET
                fullname=@f, birthdate=@b, hiredate=@h, gender=@g,
                departmentid=@d, position=@p, educationid=@e, qualificationid=@q,
                workschedule=@w, supervisorid=@s, initialexperience=@i,
                 addressid=@a, cabinetid=@cab
            WHERE employeeid=@id", conn);

        cmd.Parameters.AddWithValue("id", e.EmployeeId);
        cmd.Parameters.AddWithValue("f", e.FullName);
        cmd.Parameters.AddWithValue("b", (object?)e.BirthDate ?? DBNull.Value);
        cmd.Parameters.AddWithValue("h", (object?)e.HireDate ?? DBNull.Value);
        cmd.Parameters.AddWithValue("g", e.Gender ?? "");
        cmd.Parameters.AddWithValue("d", (object?)e.DepartmentId ?? DBNull.Value);
        cmd.Parameters.AddWithValue("p", e.Position ?? "");
        cmd.Parameters.AddWithValue("e", (object?)e.EducationId ?? DBNull.Value);
        cmd.Parameters.AddWithValue("q", (object?)e.QualificationId ?? DBNull.Value);
        cmd.Parameters.AddWithValue("w", e.WorkSchedule ?? "");
        cmd.Parameters.AddWithValue("s", (object?)e.SupervisorId ?? DBNull.Value);
        cmd.Parameters.AddWithValue("i", (object?)e.InitialExperience ?? DBNull.Value);      
        cmd.Parameters.AddWithValue("a", (object?)e.AddressId ?? DBNull.Value);
        cmd.Parameters.AddWithValue("cab", (object?)e.CabinetId ?? DBNull.Value);

        await cmd.ExecuteNonQueryAsync();
    }

    // Удаление сотрудника
    public async Task DeleteEmployeeAsync(int id)
    {
        using var conn = GetConnection();
        await conn.OpenAsync();

        // 1. Проверка: есть ли useraccount
        var checkUserCmd = new NpgsqlCommand(
            "SELECT COUNT(*) FROM useraccount WHERE employeeid = @id",
            conn);

        checkUserCmd.Parameters.AddWithValue("id", id);

        var userCount = (long)await checkUserCmd.ExecuteScalarAsync();

        if (userCount > 0)
            throw new InvalidOperationException("Нельзя удалить сотрудника, у которого есть учетная запись пользователя.");

        // 2. Проверка: есть ли допуски
        async Task<long> CheckAccess(string table)
        {
            var cmd = new NpgsqlCommand($"SELECT COUNT(*) FROM {table} WHERE employeeid = @id", conn);
            cmd.Parameters.AddWithValue("id", id);
            return (long)await cmd.ExecuteScalarAsync();
        }

        if (await CheckAccess("ecpaccess") > 0 ||
     await CheckAccess("pdnaccess") > 0 ||
     await CheckAccess("skziaccess") > 0)
        {
            throw new InvalidOperationException("Нельзя удалить сотрудника, у которого есть зарегистрированные допуски.");
        }


        // 3. Проверка: является ли сотрудник руководителем
        var checkSupervisorCmd = new NpgsqlCommand(
            "SELECT COUNT(*) FROM employee WHERE supervisorid = @id",
            conn);

        checkSupervisorCmd.Parameters.AddWithValue("id", id);

        var supervisorCount = (long)await checkSupervisorCmd.ExecuteScalarAsync();

        if (supervisorCount > 0)
            throw new InvalidOperationException("Нельзя удалить сотрудника, который является руководителем других сотрудников.");

        // 4. Удаление сотрудника
        var cmd = new NpgsqlCommand(
            "DELETE FROM employee WHERE employeeid=@id",
            conn);

        cmd.Parameters.AddWithValue("id", id);

        await cmd.ExecuteNonQueryAsync();
    }

}
