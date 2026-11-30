using Application.DTOs.Rooms;
using Domain.Models;

namespace Application.Mappings;

public static class RoomMappings
{
    public static RoomDTO ToDto(this Room r) => new()
    {
        Name = r.Name,
        IsActive = r.IsActive
    };
}
