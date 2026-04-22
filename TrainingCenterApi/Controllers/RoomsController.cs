using Microsoft.AspNetCore.Mvc;
using TrainingCenterApi.Data;
using TrainingCenterApi.Models;

namespace TrainingCenterApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RoomsController : ControllerBase
{
    [HttpGet]
    public ActionResult<IEnumerable<Room>> GetAll([FromQuery] int? minCapacity, [FromQuery] bool? hasProjector, [FromQuery] bool? activeOnly)
    {
        IEnumerable<Room> query = InMemoryData.Rooms;

        if (minCapacity.HasValue)
        {
            query = query.Where(r => r.Capacity >= minCapacity.Value);
        }

        if (hasProjector.HasValue)
        {
            query = query.Where(r => r.HasProjector == hasProjector.Value);
        }

        if (activeOnly == true)
        {
            query = query.Where(r => r.IsActive);
        }

        return Ok(query);
    }

    [HttpGet("{id:int}")]
    public ActionResult<Room> GetById(int id)
    {
        var room = InMemoryData.Rooms.FirstOrDefault(r => r.Id == id);
        return room is null ? NotFound() : Ok(room);
    }

    [HttpGet("building/{buildingCode}")]
    public ActionResult<IEnumerable<Room>> GetByBuildingCode(string buildingCode)
    {
        var rooms = InMemoryData.Rooms
            .Where(r => string.Equals(r.BuildingCode, buildingCode, StringComparison.OrdinalIgnoreCase))
            .ToList();

        return Ok(rooms);
    }

    [HttpPost]
    public ActionResult<Room> Create([FromBody] Room room)
    {
        var nextId = InMemoryData.Rooms.Count == 0 ? 1 : InMemoryData.Rooms.Max(r => r.Id) + 1;
        room.Id = nextId;

        InMemoryData.Rooms.Add(room);

        return CreatedAtAction(nameof(GetById), new { id = room.Id }, room);
    }

    [HttpPut("{id:int}")]
    public IActionResult Update(int id, [FromBody] Room updatedRoom)
    {
        var room = InMemoryData.Rooms.FirstOrDefault(r => r.Id == id);
        if (room is null)
        {
            return NotFound();
        }

        room.Name = updatedRoom.Name;
        room.BuildingCode = updatedRoom.BuildingCode;
        room.Floor = updatedRoom.Floor;
        room.Capacity = updatedRoom.Capacity;
        room.HasProjector = updatedRoom.HasProjector;
        room.IsActive = updatedRoom.IsActive;

        return Ok(room);
    }

    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        var room = InMemoryData.Rooms.FirstOrDefault(r => r.Id == id);
        if (room is null)
        {
            return NotFound();
        }

        var hasAnyReservations = InMemoryData.Reservations.Any(r => r.RoomId == id);
        if (hasAnyReservations)
        {
            return Conflict(new { message = "Nie mozna usunac sali z istniejacymi rezerwacjami." });
        }

        InMemoryData.Rooms.Remove(room);
        return NoContent();
    }
}
