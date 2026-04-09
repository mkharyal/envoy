using Microsoft.AspNetCore.Mvc;

namespace CoffeeAPI.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class CoffeeController : ControllerBase
    {
        private static readonly string[] coffees =
        [
            "Espresso", "Americano", "Latte", "Cappuccino", "Mocha"
        ];

        [HttpGet]
        public ActionResult Get()
        {
            var random = new Random();
            var randomCoffee = coffees[random.Next(coffees.Length)];
            return Ok(randomCoffee);
        }
    }
}