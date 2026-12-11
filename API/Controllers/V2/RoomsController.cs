using API.Extensions;
using Application.DTOs.RoomDtos;
using Application.Interfaces.Services;
using Application.Responses;
using Asp.Versioning;
using Domain.Constants;
using Domain.Filters;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers.V2;

[Authorize]
[ApiController]
[ApiVersion("2.0")]
[Route("api/v{version:apiVersion}/[controller]")]
public class RoomsController(IRoomService service) : ControllerBase
{
    private readonly IRoomService _service = service;

    [HttpGet]
    public async Task<IActionResult> GetRooms([FromQuery] RoomFilter filter)
    {
        var rooms = await _service.GetRoomsAsync(filter);
        if(!rooms.Success)
            return this.ToActionResult(rooms);

        var dataRooms = new PagedResult<RoomV2Dto>
        {
            Data = rooms.Data!.Data.Select(r => new RoomV2Dto {Title = r.Name, IsActive = r.IsActive}).ToList(),
            Page = rooms.Data.Page,
            PageSize = rooms.Data.PageSize,
            TotalCount = rooms.Data.TotalCount
        };

        return this.ToActionResult(
            GenericResponse<PagedResult<RoomV2Dto>>.Ok(dataRooms, rooms.Message, rooms.Code));
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetRoom(int id)
    {
        var room = await _service.GetRoomAsync(id);
        if(!room.Success)
            return this.ToActionResult(room);

        var r = room.Data!;
        var dataRoom = new RoomV2Dto {Title = r.Name, IsActive = r.IsActive};

        return this.ToActionResult(
            GenericResponse<RoomV2Dto>.Ok(dataRoom, room.Message, room.Code));
    }

    [Authorize(Roles = AppRoles.AdminOrManager)]
    [HttpPost]
    public async Task<IActionResult> AddRoom(SaveRoomV2Dto dto)
    {
        var add = await _service.AddRoomAsync(new RoomDto {Name = dto.Title});
        return this.ToActionResult(add);
    }

    [Authorize(Policy = AppPolicies.RegistryDepartment)]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateRoom(SaveRoomV2Dto dto, int id)
    {
        var update = await _service.UpdateRoomAsync(new RoomDto {Name = dto.Title}, id);
        return this.ToActionResult(update);
    }

    [Authorize(Roles = AppRoles.Admin)]
    [HttpPatch("{id:int}/deactivate")]
    public async Task<IActionResult> PatchRoom(DeactivateRoomDto deactivateRoomDto, int id)
    {
        var patch = await _service.PatchRoomAsync(deactivateRoomDto, id);
        return this.ToActionResult(patch);
    }
}
