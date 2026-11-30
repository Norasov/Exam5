namespace Domain.Filters;

public class DoctorFilter
{
    public string? FullName { get; set; }
    public string? Specialty { get; set; }
    public bool? IsActive { get; set; }
    public DateOnly? Hiredat { get; set; }

    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}
