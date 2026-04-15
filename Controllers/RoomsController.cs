using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace zad5.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RoomsController : ControllerBase
    {
        
        [HttpGet]
        public IActionResult Get()
        {
            return Ok();
        }
    }
}
