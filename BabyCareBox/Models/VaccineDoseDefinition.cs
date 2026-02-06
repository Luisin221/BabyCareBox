using SQLite;

public class VaccineDoseDefinition
{
    [PrimaryKey]
    public int Id { get; set; }

    [NotNull]
    public string GroupLabel { get; set; } = string.Empty;

    [NotNull]
    public string VaccineName { get; set; } = string.Empty;

    [NotNull]
    public string DoseLabel { get; set; } = string.Empty;

    public int TargetAgeMonths { get; set; }
    public int TargetAgeDays { get; set; }

    public int? MinAgeDays { get; set; }
    public int? MinIntervalDays { get; set; }

    public string? Prevents { get; set; }
    public string? NormalReactions { get; set; }
    public string? AlarmSigns { get; set; }
    public string? Notes { get; set; }
}

