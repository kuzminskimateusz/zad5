using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using zad5.Models;

namespace zad5.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReservationsController : ControllerBase
    {
        private List<Reservation> reservations = StaticLists.reservations;
        private List<Room> rooms = StaticLists.rooms;
        
        [HttpGet]
        public IActionResult Get()
        {
            return Ok(reservations);
        }
        
        [HttpGet("{id:int}")]
        public IActionResult GetById(int id)
        {
            var x =  reservations.Find(x => x.Id == id);
            if (x == null)
            {
                return NotFound("Reservation not found");
            }
            return Ok(x);
        }
        
        [HttpPost]
        public IActionResult Create([FromBody] Reservation reservation)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            
            var room = rooms.Find(x => x.Id == reservation.RoomId);
            if (room == null)
            {
                return BadRequest("Room not found");
            }

            if (!room.IsActive)
            {
                return BadRequest("Room is not active");
            }
            
            DateTime.TryParse(reservation.StartTime, out DateTime startTime);
            DateTime.TryParse(reservation.EndTime, out DateTime endTime);
            bool checkOverlap = reservations.Any(x=> x.Date == reservation.Date &&
                                                     x.RoomId == reservation.RoomId 
                                                     && DateTime.TryParse(x.StartTime, out DateTime startTime2) 
                                                     && DateTime.TryParse(x.EndTime, out DateTime endTime2) &&
                                                     startTime2 < endTime && endTime2 > startTime
                                                     );
            if (checkOverlap) return BadRequest("Reservation overlap");
            
            var created = new Reservation()
            {
                Id = reservations.Count + 1,
                RoomId = reservation.RoomId,
                OrganizerName = reservation.OrganizerName,
                Topic = reservation.Topic,
                Date = reservation.Date,
                StartTime = reservation.StartTime,
                EndTime = reservation.EndTime,
                Status = reservation.Status,
            };
            

            reservations.Add(created);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }
        
        [HttpDelete("{id:int}")]
        public IActionResult Delete(int id)
        {
            var reservation = reservations.Find(x => x.Id == id);
            if (reservation == null)
            {
                return NotFound();
            }
            reservations.Remove(reservation);
            
            return NoContent();
        }
        
        [HttpPut("{id:int}")]
        public IActionResult Update(int id, Reservation reservation)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            
            var exist = reservations.FirstOrDefault(x => x.Id == id);
            if (exist == null) return NotFound();
            
            exist.Id = reservation.Id;
            exist.RoomId = reservation.RoomId;
            exist.OrganizerName = reservation.OrganizerName;
            exist.Topic = reservation.Topic;
            exist.StartTime = reservation.StartTime;
            exist.EndTime = reservation.EndTime;
            exist.Status = reservation.Status;
            exist.Date = reservation.Date;
            
            
            return NoContent();
        }
    }
}
