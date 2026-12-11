namespace Application.DTOs.PatientDtos;

public class PatientDto
{
    public string FullName { get; set; } = null!;
    public string Phone { get; set; } = null!;
    public DateOnly? BirthDate { get; set; }
    public bool IsActive { get; set; } = true;
}
