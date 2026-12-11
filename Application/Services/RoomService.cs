using Application.DTOs.RoomDtos;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Application.Mappings;
using Application.Responses;
using Domain.Filters;
using Domain.Models;
using Microsoft.Extensions.Caching.Memory;

namespace Application.Services;

public class RoomService(IRoomRepository repository, IMemoryCache cache) : IRoomService
{
    // Списки кэшируются по фильтру. При любой записи увеличиваем версию —
    // все старые ключи списков сразу перестают использоваться и сами истекут.
    private const string ListVersionKey = "rooms:version";
    private readonly IRoomRepository _repository = repository;
    private readonly IMemoryCache _cache = cache;

    private static string RoomKey(int id) => $"rooms:{id}";

    private int ListVersion => _cache.GetOrCreate(ListVersionKey, entry =>
    {
        entry.Priority = CacheItemPriority.NeverRemove;
        return 0;
    });

    private string ListKey(RoomFilter f) =>
        $"rooms:v{ListVersion}:{f.Name}:{f.IsActive}:{f.Page}:{f.PageSize}";

    private void InvalidateCache(int? id = null)
    {
        _cache.Set(ListVersionKey, ListVersion + 1,
            new MemoryCacheEntryOptions { Priority = CacheItemPriority.NeverRemove });

        if (id is not null)
            _cache.Remove(RoomKey(id.Value));
    }

    public async Task<GenericResponse<bool>> AddRoomAsync(RoomDto roomDto)
    {
        if (string.IsNullOrWhiteSpace(roomDto.Name))
            return GenericResponse<bool>.Fail("Необходимо заполнить название палаты.");

        Room room = new()
        {
            Name = roomDto.Name.Trim()
        };

        var add = await _repository.AddRoomAsync(room);
        if (!add)
            return GenericResponse<bool>.Fail("Не удалось добавить.");

        InvalidateCache();

        return GenericResponse<bool>.Ok(add, "Created", 201);
    }

    public async Task<GenericResponse<RoomDto>> GetRoomAsync(int id)
    {
        if (_cache.TryGetValue(RoomKey(id), out RoomDto? cached))
            return GenericResponse<RoomDto>.Ok(cached!);

        var room = await _repository.GetRoomAsync(id);
        if (room is null)
            return GenericResponse<RoomDto>.Fail("Нет палаты с таким идентификатором.", 404);

        var dto = room.ToDto();
        _cache.Set(RoomKey(id), dto, TimeSpan.FromMinutes(10));

        return GenericResponse<RoomDto>.Ok(dto);
    }

    public async Task<GenericResponse<PagedResult<RoomDto>>> GetRoomsAsync(RoomFilter filter)
    {
        if (filter.Page < 1) filter.Page = 1;
        if (filter.PageSize < 1) filter.PageSize = 10;
        filter.Name = string.IsNullOrWhiteSpace(filter.Name) ? null : filter.Name.Trim();

        var key = ListKey(filter);
        if (_cache.TryGetValue(key, out PagedResult<RoomDto>? cached))
            return GenericResponse<PagedResult<RoomDto>>.Ok(cached!);

        var result = await _repository.GetRoomsAsync(filter);

        var dto = new PagedResult<RoomDto>
        {
            Data = result.Data.Select(r => r.ToDto()).ToList(),
            Page = result.Page,
            PageSize = result.PageSize,
            TotalCount = result.TotalCount
        };

        _cache.Set(key, dto, TimeSpan.FromMinutes(10));

        return GenericResponse<PagedResult<RoomDto>>.Ok(dto);
    }

    public async Task<GenericResponse<bool>> PatchRoomAsync(DeactivateRoomDto deactivateRoomDto, int id)
    {
        var patch = await _repository.GetRoomAsync(id);
        if (patch is null)
            return GenericResponse<bool>.Fail("Нет палаты с таким идентификатором.", 404);

        patch.IsActive = deactivateRoomDto.IsActive;

        var updated = await _repository.PatchRoomAsync(patch);
        if (!updated)
            return GenericResponse<bool>.Fail("Не удалось обновить.");

        InvalidateCache(id);

        return GenericResponse<bool>.Ok(updated);
    }

    public async Task<GenericResponse<bool>> UpdateRoomAsync(RoomDto roomDto, int id)
    {
        var update = await _repository.GetRoomAsync(id);
        if (update is null)
            return GenericResponse<bool>.Fail("Нет палаты с таким идентификатором.", 404);

        if (string.IsNullOrWhiteSpace(roomDto.Name))
            return GenericResponse<bool>.Fail("Необходимо заполнить название палаты.");

        update.Name = roomDto.Name.Trim();

        var updated = await _repository.UpdateRoomAsync(update);
        if (!updated)
            return GenericResponse<bool>.Fail("Не удалось обновить.");

        InvalidateCache(id);

        return GenericResponse<bool>.Ok(updated);
    }
}
