using API.Extensions;
using Application.DTOs.RoomDtos;
using Application.Interfaces.Services;
using Asp.Versioning;
using Domain.Constants;
using Domain.Filters;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers.V1;

[Authorize]
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
public class RoomsController(IRoomService service) : ControllerBase
{
    private readonly IRoomService _service = service;

    [HttpGet]
    public async Task<IActionResult> GetRooms([FromQuery] RoomFilter filter)
    {
        var rooms = await _service.GetRoomsAsync(filter);
        return this.ToActionResult(rooms);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetRoom(int id)
    {
        var room = await _service.GetRoomAsync(id);
        return this.ToActionResult(room);
    }

    [Authorize(Roles = AppRoles.AdminOrManager)]
    [HttpPost]
    public async Task<IActionResult> AddRoom(RoomDto roomDto)
    {
        var add = await _service.AddRoomAsync(roomDto);
        return this.ToActionResult(add);
    }

    [Authorize(Policy = AppPolicies.RegistryDepartment)]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateRoom(RoomDto roomDto, int id)
    {
        var update = await _service.UpdateRoomAsync(roomDto, id);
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
