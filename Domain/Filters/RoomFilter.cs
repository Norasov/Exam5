namespace Domain.Filters;

public class RoomFilter
{
    public string? Name {get;set;}
    public bool? IsActive {get;set;}

    public int Page {get;set;}
    public int PageSize {get;set;}
}
