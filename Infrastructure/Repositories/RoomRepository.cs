using Application.Responses;
using Domain.Filters;
using Application.Interfaces.Repositories;
using Domain.Models;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class RoomRepository(AppDbContext context):IRoomRepository
{
    private readonly AppDbContext _context = context;
    public async Task<bool> AddRoomAsync(Room room)
    {
        _context.Rooms.Add(room);
        return await _context.SaveChangesAsync()>0;
    }

    public async Task<Room?> GetRoomAsync(int id)
    {
        return await _context.Rooms.FindAsync(id);
    }

    public async Task<PagedResult<Room>> GetRoomsAsync(RoomFilter filter)
    {
        var query = _context.Rooms.AsNoTracking();

        if(!string.IsNullOrWhiteSpace(filter.Name))
            query = query.Where(r => r.Name.ToLower().Contains(filter.Name.ToLower()));

        if(filter.IsActive is not null)
            query = query.Where(r => r.IsActive == filter.IsActive);

        var totalCount = await query.CountAsync();
        
        var items = await query 
            .OrderBy(r=> r.Id)
            .Skip((filter.Page -1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToListAsync();

        return new PagedResult<Room>
        {
            Data = items,
            Page = filter.Page,
            PageSize = filter.PageSize,
            TotalCount = totalCount
        };
    }

    public async Task<bool> PatchRoomAsync(Room room)
    {
        _context.Entry(room).Property(r => r.IsActive).IsModified = true;
        return await _context.SaveChangesAsync()>0;
    }

    public async Task<bool> UpdateRoomAsync(Room room)
    {
        _context.Rooms.Update(room);
        return await _context.SaveChangesAsync()>0;
    }

}