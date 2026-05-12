using Microsoft.AspNetCore.Mvc;

namespace Marvel.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class Avengers : ControllerBase
    {
        [HttpGet]
        public string Strongest()
        {
            return "Iron Man!";
        }
    }
}
