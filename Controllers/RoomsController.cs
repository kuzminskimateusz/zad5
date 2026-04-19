using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using zad5.Models;

namespace zad5.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RoomsController : ControllerBase
    {
        private List<Room> rooms = StaticLists.rooms;
        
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
        
        [HttpDelete("{id:int}")]
        public IActionResult Delete(int id)
        {
            var room = rooms.Find(x => x.Id == id);
            if (room == null)
            {
                return NotFound();
            }
            rooms.Remove(room);
            
            return NoContent();
        }

        [HttpPut("{id:int}")]
        public IActionResult Update(int id, Room room)
        {
            var exist = rooms.FirstOrDefault(x => x.Id == id);
            if (exist == null) return NotFound();
            
            exist.Id = room.Id;
            exist.Name = room.Name;
            exist.IsActive = room.IsActive;
            exist.BuildingCode = room.BuildingCode;
            exist.Capacity = room.Capacity;
            exist.Floor = room.Floor;
            exist.HasProjector = room.HasProjector;
            
            return NoContent();
        }
    }
}
