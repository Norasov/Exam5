namespace Application.DTOs.DoctorDtos;

public class DoctorV2Dto
{
    public string FullName { get; set; } = null!;
    public string Specialty { get; set; } = null!;
    public DateOnly HireDate { get; set; }
    public bool IsActive { get; set; }
}
