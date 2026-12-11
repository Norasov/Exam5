namespace Application.DTOs.PatientDtos;

public class PatientV2Dto
{
    public string Name { get; set; } = null!;
    public string Phone { get; set; } = null!;
    public DateOnly? BirthDate { get; set; }
    public bool IsActive { get; set; }
}
