using Application.DTOs.Rooms;
using Application.HttpStatusCodes;
using Application.Responses;
using Domain.Filters;
using Domain.Models;

namespace Application.Interfaces;

public interface IRoomService
{
    Task<ServiceStatusCodes<bool>> AddRoomAsync(RoomDTO roomDTO);
    Task<ServiceStatusCodes<bool>> UpdateRoomAsync(RoomDTO roomDTO, int id);
    Task<ServiceStatusCodes<bool>> PatchRoomAsync(DeactivateRoomDTO roomDTO, int id);
    Task<ServiceStatusCodes<PagedResult<RoomDTO>>> GetRoomsAsync(RoomFilter filter);
    Task<ServiceStatusCodes<RoomDTO>> GetRoomAsync(int id);
}
