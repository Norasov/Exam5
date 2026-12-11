using Application.DTOs.RoomDtos;
using Application.Responses;
using Domain.Filters;

namespace Application.Interfaces.Services;

public interface IRoomService
{
    Task<GenericResponse<bool>> AddRoomAsync(RoomDto roomDto);
    Task<GenericResponse<bool>> UpdateRoomAsync(RoomDto roomDto, int id);
    Task<GenericResponse<bool>> PatchRoomAsync(DeactivateRoomDto deactivateRoomDto, int id);
    Task<GenericResponse<PagedResult<RoomDto>>> GetRoomsAsync(RoomFilter filter);
    Task<GenericResponse<RoomDto>> GetRoomAsync(int id);
}
