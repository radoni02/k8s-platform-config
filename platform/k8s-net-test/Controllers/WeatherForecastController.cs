using Microsoft.AspNetCore.Mvc;

namespace k8s_net_test.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class WeatherForecastController : ControllerBase
    {
        private static readonly string[] Summaries = new[]
        {
            "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
        };

        private readonly TestContext _context;
        private readonly ILogger<WeatherForecastController> _logger;

        public WeatherForecastController(ILogger<WeatherForecastController> logger, TestContext context)
        {
            _logger = logger;
            _context = context;
        }

        [HttpGet("NoProblem")]
        public IActionResult NoProblem()
        {
            _context.models.Add(new model(Random.Shared.Next(),"kaczka",5));
            _context.SaveChanges();
            _logger.LogWarning("ok");
            return Ok();
        }
        [HttpGet("Problem")]
        public IActionResult Problem()
        {
            _logger.LogWarning("Problem");
            Environment.Exit(1);
            return Ok();
        }

        [HttpGet(Name = "GetWeatherForecast")]
        public IEnumerable<WeatherForecast> Get()
        {
            return Enumerable.Range(1, 5).Select(index => new WeatherForecast
            {
                Date = DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
                TemperatureC = Random.Shared.Next(-20, 55),
                Summary = Summaries[Random.Shared.Next(Summaries.Length)]
            })
            .ToArray();
        }
    }
}
