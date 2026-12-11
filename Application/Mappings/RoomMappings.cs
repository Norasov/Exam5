using Application.DTOs.RoomDtos;
using Domain.Models;

namespace Application.Mappings;

public static class RoomMappings
{
    public static RoomDto ToDto(this Room r) => new()
    {
        Name = r.Name,
        IsActive = r.IsActive
    };
}
