namespace Domain.Filters;

public class PatientFilter
{
    public string? FullName {get;set;}
    public string? Phone {get;set;}
    public DateOnly? BirthDate {get;set;}
    public bool? IsActive {get;set;}
    public DateTime? CreatedAt {get;set;}

    public int Page {get;set;} =1;
    public int PageSize {get;set;} = 10;
}
