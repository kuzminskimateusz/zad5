namespace zad5.Models;

public static class StaticLists
{
    public static List<Reservation> reservations = new List<Reservation>()
    {
        new Reservation()
        {
            Id = 1, RoomId = 1, OrganizerName = "Agnieszka K",
            Topic = "Nauka Angielskiego",
            Date = "2026-04-15",
            StartTime = "10:30:00",
            EndTime = "12:30:00",
            Status = "confirmed"
        },
        new Reservation()
        {
            Id = 2, RoomId = 2, OrganizerName = "Kuba A",
            Topic = "Nauka Hiszpańskiego",
            Date = "2026-04-16",
            StartTime = "12:30:00",
            EndTime = "14:30:00",
            Status = "canceled"
        },
        new Reservation()
        {
            Id = 3, RoomId = 3, OrganizerName = "Igor Z",
            Topic = "Nauka Niemieckiego",
            Date = "2026-04-15",
            StartTime = "12:30:00",
            EndTime = "17:30:00",
            Status = "planned"
        },
    };

    public static List<Room> rooms = new List<Room>
    {
        new Room
        {
            Id = 1, Name = "Lab 204", BuildingCode = "B", Capacity = 20, Floor = 3, HasProjector = true,
            IsActive = true
        },
        new Room
        {
            Id = 2, Name = "Lab 205", BuildingCode = "B", Capacity = 18, Floor = 2, HasProjector = true,
            IsActive = true
        },
        new Room
        {
            Id = 3, Name = "Lab 206", BuildingCode = "A", Capacity = 16, Floor = 1, HasProjector = false,
            IsActive = true
        }
    };
}