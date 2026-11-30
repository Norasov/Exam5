using Application.Responses;
using Domain.Filters;
using Domain.Models;

namespace Domain.Interfaces;

public interface IRoomRepository
{
    Task<bool> AddRoomAsync(Room room);
    Task<bool> UpdateRoomAsync(Room room);
    Task<bool> PatchRoomAsync(Room room);
    Task<PagedResult<Room>> GetRoomsAsync(RoomFilter filter);
    Task<Room?> GetRoomAsync(int id);
}
