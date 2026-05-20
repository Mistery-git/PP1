using System;

namespace PP1b2.Models;

public class Employee
{
    public int EmployeeId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public DateTime? BirthDate { get; set; }
    public DateTime? HireDate { get; set; }
    public string Gender { get; set; } = string.Empty;

    public int? DepartmentId { get; set; }
    public string Position { get; set; } = string.Empty; 

    public int? EducationId { get; set; }
    public int? QualificationId { get; set; }

    public string WorkSchedule { get; set; } = string.Empty;
    public int? SupervisorId { get; set; }

    public int? InitialExperience { get; set; }

    public int CalculatedExperience
    {
        get
        {
            if (HireDate == null)
                return InitialExperience ?? 0;

            int years = DateTime.Now.Year - HireDate.Value.Year;

            if (DateTime.Now < HireDate.Value.AddYears(years))
                years--;

            return (InitialExperience ?? 0) + years;
        }
    }


    public int? AddressId { get; set; }
    public int? CabinetId { get; set; }
    public string? DepartmentName { get; set; }
    public string? CabinetName { get; set; }
    public string? EducationName { get; set; }
    public string? QualificationName { get; set; }

    public string? AddressName { get; set; }
    public string? SupervisorName { get; set; }

    public string? EcpAccess { get; set; }
    public string? PdnAccess { get; set; }
    public string? SkziAccess { get; set; }

}
