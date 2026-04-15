using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using zad5.Models;

namespace zad5.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RoomsController : ControllerBase
    {
        private static List<Room> rooms = new List<Room>
        {
            new Room
            {
                Id = 1, Name = "Lab 204", BuildingCode = "B", Capacity = 20, Floor = 3, HasProjector = true,
                IsActive = true
            },
            new Room
            {
                Id = 2, Name = "Lab 205", BuildingCode = "B", Capacity = 18, Floor = 2, HasProjector = true,
                IsActive = false
            },
            new Room
            {
                Id = 3, Name = "Lab 206", BuildingCode = "A", Capacity = 16, Floor = 1, HasProjector = false,
                IsActive = true
            }
        };
        
        [HttpGet]
        public IActionResult Get()
        {
            return Ok(rooms);
        }
        
        [HttpGet("{id:int}")]
        public IActionResult GetById(int id)
        {
            var x =  rooms.Find(x => x.Id == id);
            if (x == null)
            {
               return NotFound("Room not found");
            }
            return Ok(x);
        }
        
        [HttpPost]
        public IActionResult Create(Room room)
        {
            var created = new Room()
            {
                Id = rooms.Count + 1,
                Name = room.Name,
                BuildingCode = room.BuildingCode,
                Capacity = room.Capacity,
                Floor = room.Floor,
                HasProjector = room.HasProjector,
                IsActive = room.IsActive
            };

            rooms.Add(created);
            return CreatedAtAction(nameof(GetById), new { id = room.Id }, room);
        }
    }
}
