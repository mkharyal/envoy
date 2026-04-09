using Microsoft.AspNetCore.Mvc;

namespace TeaAPI.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class TeaController : ControllerBase
    {
        private static readonly string[] teas =
        [
            "Green Tea", "Black Tea", "White Tea", "Oolong Tea", "Herbal Tea"
        ];

        [HttpGet]
        public ActionResult Get()
        {
            var random = new Random();
            var randomTea = teas[random.Next(teas.Length)];
            return Ok(randomTea);
        }
    }
}