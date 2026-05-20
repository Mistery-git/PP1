using System;

namespace PP1b2.Models;

public class Qualification
{
    public int QualificationId { get; set; }
    public DateTime? LastQualifDate { get; set; }
    public DateTime? NextQualifDate { get; set; }

    public string QualificationName { get; set; } = string.Empty;
}

