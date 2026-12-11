namespace Application.DTOs.DoctorDtos;

public class SaveDoctorV2Dto
{
    public string FullName { get; set; } = null!;
    public string Specialty { get; set; } = null!;
    public DateOnly HireDate { get; set; }
}
