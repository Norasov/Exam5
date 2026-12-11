namespace Application.DTOs.PatientDtos;

public class SavePatientV2Dto
{
    public string Name { get; set; } = null!;
    public string Phone { get; set; } = null!;
    public DateOnly? BirthDate { get; set; }
}
