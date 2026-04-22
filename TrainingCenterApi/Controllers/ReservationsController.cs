using Microsoft.AspNetCore.Mvc;
using TrainingCenterApi.Data;
using TrainingCenterApi.Models;

namespace TrainingCenterApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReservationsController : ControllerBase
{
    [HttpGet]
    public ActionResult<IEnumerable<Reservation>> GetAll([FromQuery] DateOnly? date, [FromQuery] string? status, [FromQuery] int? roomId)
    {
        IEnumerable<Reservation> query = InMemoryData.Reservations;

        if (date.HasValue)
        {
            query = query.Where(r => r.Date == date.Value);
        }

        if (!string.IsNullOrWhiteSpace(status))
        {
            query = query.Where(r => string.Equals(r.Status, status, StringComparison.OrdinalIgnoreCase));
        }

        if (roomId.HasValue)
        {
            query = query.Where(r => r.RoomId == roomId.Value);
        }

        return Ok(query);
    }

    [HttpGet("{id:int}")]
    public ActionResult<Reservation> GetById(int id)
    {
        var reservation = InMemoryData.Reservations.FirstOrDefault(r => r.Id == id);
        return reservation is null ? NotFound() : Ok(reservation);
    }

    [HttpPost]
    public ActionResult<Reservation> Create([FromBody] Reservation reservation)
    {
        var room = InMemoryData.Rooms.FirstOrDefault(r => r.Id == reservation.RoomId);
        if (room is null)
        {
            return NotFound(new { message = "Sala nie istnieje." });
        }

        if (!room.IsActive)
        {
            return Conflict(new { message = "Nie mozna dodac rezerwacji dla nieaktywnej sali." });
        }

        var hasConflict = HasTimeConflict(reservation.RoomId, reservation.Date, reservation.StartTime, reservation.EndTime);
        if (hasConflict)
        {
            return Conflict(new { message = "Rezerwacja koliduje czasowo z inna rezerwacja tej samej sali." });
        }

        var nextId = InMemoryData.Reservations.Count == 0 ? 1 : InMemoryData.Reservations.Max(r => r.Id) + 1;
        reservation.Id = nextId;

        InMemoryData.Reservations.Add(reservation);

        return CreatedAtAction(nameof(GetById), new { id = reservation.Id }, reservation);
    }

    [HttpPut("{id:int}")]
    public IActionResult Update(int id, [FromBody] Reservation updatedReservation)
    {
        var reservation = InMemoryData.Reservations.FirstOrDefault(r => r.Id == id);
        if (reservation is null)
        {
            return NotFound();
        }

        var room = InMemoryData.Rooms.FirstOrDefault(r => r.Id == updatedReservation.RoomId);
        if (room is null)
        {
            return NotFound(new { message = "Sala nie istnieje." });
        }

        if (!room.IsActive)
        {
            return Conflict(new { message = "Nie mozna przypisac rezerwacji do nieaktywnej sali." });
        }

        var hasConflict = HasTimeConflict(
            updatedReservation.RoomId,
            updatedReservation.Date,
            updatedReservation.StartTime,
            updatedReservation.EndTime,
            excludedReservationId: id);

        if (hasConflict)
        {
            return Conflict(new { message = "Rezerwacja koliduje czasowo z inna rezerwacja tej samej sali." });
        }

        reservation.RoomId = updatedReservation.RoomId;
        reservation.OrganizerName = updatedReservation.OrganizerName;
        reservation.Topic = updatedReservation.Topic;
        reservation.Date = updatedReservation.Date;
        reservation.StartTime = updatedReservation.StartTime;
        reservation.EndTime = updatedReservation.EndTime;
        reservation.Status = updatedReservation.Status;

        return Ok(reservation);
    }

    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        var reservation = InMemoryData.Reservations.FirstOrDefault(r => r.Id == id);
        if (reservation is null)
        {
            return NotFound();
        }

        InMemoryData.Reservations.Remove(reservation);
        return NoContent();
    }

    private static bool HasTimeConflict(int roomId, DateOnly date, TimeOnly startTime, TimeOnly endTime, int? excludedReservationId = null)
    {
        return InMemoryData.Reservations.Any(existing =>
            existing.RoomId == roomId &&
            existing.Date == date &&
            !string.Equals(existing.Status, "cancelled", StringComparison.OrdinalIgnoreCase) &&
            (!excludedReservationId.HasValue || existing.Id != excludedReservationId.Value) &&
            startTime < existing.EndTime &&
            endTime > existing.StartTime);
    }
}
