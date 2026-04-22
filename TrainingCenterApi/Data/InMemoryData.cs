using TrainingCenterApi.Models;

namespace TrainingCenterApi.Data;

public static class InMemoryData
{
    public static List<Room> Rooms { get; } =
    [
        new Room { Id = 1, Name = "Aula 101", BuildingCode = "A", Floor = 1, Capacity = 60, HasProjector = true, IsActive = true },
        new Room { Id = 2, Name = "Lab 204", BuildingCode = "B", Floor = 2, Capacity = 24, HasProjector = true, IsActive = true },
        new Room { Id = 3, Name = "Sala C12", BuildingCode = "C", Floor = 1, Capacity = 16, HasProjector = false, IsActive = true },
        new Room { Id = 4, Name = "Warsztat 305", BuildingCode = "B", Floor = 3, Capacity = 30, HasProjector = true, IsActive = false },
        new Room { Id = 5, Name = "Sala Spotkan 02", BuildingCode = "A", Floor = 0, Capacity = 10, HasProjector = false, IsActive = true }
    ];

    public static List<Reservation> Reservations { get; } =
    [
        new Reservation
        {
            Id = 1,
            RoomId = 1,
            OrganizerName = "Jan Nowak",
            Topic = "Warsztaty ASP.NET Core",
            Date = new DateOnly(2026, 5, 10),
            StartTime = new TimeOnly(9, 0),
            EndTime = new TimeOnly(11, 0),
            Status = "confirmed"
        },
        new Reservation
        {
            Id = 2,
            RoomId = 2,
            OrganizerName = "Anna Kowalska",
            Topic = "HTTP i REST",
            Date = new DateOnly(2026, 5, 10),
            StartTime = new TimeOnly(10, 0),
            EndTime = new TimeOnly(12, 30),
            Status = "planned"
        },
        new Reservation
        {
            Id = 3,
            RoomId = 3,
            OrganizerName = "Marek Zielinski",
            Topic = "Konsultacje projektowe",
            Date = new DateOnly(2026, 5, 11),
            StartTime = new TimeOnly(13, 0),
            EndTime = new TimeOnly(14, 30),
            Status = "confirmed"
        },
        new Reservation
        {
            Id = 4,
            RoomId = 1,
            OrganizerName = "Katarzyna Wisla",
            Topic = "Przeglad sprintu",
            Date = new DateOnly(2026, 5, 11),
            StartTime = new TimeOnly(15, 0),
            EndTime = new TimeOnly(16, 0),
            Status = "planned"
        },
        new Reservation
        {
            Id = 5,
            RoomId = 5,
            OrganizerName = "Piotr Mazur",
            Topic = "Spotkanie organizacyjne",
            Date = new DateOnly(2026, 5, 12),
            StartTime = new TimeOnly(8, 30),
            EndTime = new TimeOnly(9, 30),
            Status = "cancelled"
        },
        new Reservation
        {
            Id = 6,
            RoomId = 2,
            OrganizerName = "Agnieszka Polak",
            Topic = "Szkolenie QA",
            Date = new DateOnly(2026, 5, 12),
            StartTime = new TimeOnly(12, 0),
            EndTime = new TimeOnly(14, 0),
            Status = "confirmed"
        }
    ];
}
