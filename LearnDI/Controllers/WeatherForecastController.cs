using LearnDI.ActionFilter;
using Microsoft.AspNetCore.Mvc;

namespace LearnDI.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class WeatherForecastController : ControllerBase
    {
        private readonly ICartCalculator _calculator1;
        private readonly ICartCalculator _calculator2;
        private readonly ICartSession _session1;
        private readonly ICartSession _session2;
        private readonly ICartStatistics _statistics;

        public WeatherForecastController(
            ICartCalculator calculator1,
            ICartCalculator calculator2,
            ICartSession session1,
            ICartSession session2,
            ICartStatistics statistics)
        {
            _calculator1 = calculator1;
            _calculator2 = calculator2;
            _session1 = session1;
            _session2 = session2;
            _statistics = statistics;
        }

        [HttpGet("check")]
        public IActionResult Check()
        {
            _statistics.Increment();

            return Ok(new
            {
                Calculator1 = _calculator1.Id,
                Calculator2 = _calculator2.Id,
                Session1 = _session1.Id,
                Session2 = _session2.Id,
                StatisticsId = _statistics.Id,
                TotalCartsCreated = _statistics.TotalCartsCreated
            });
        }

        [HttpGet("get-car-list")]
        [LogActionFilter]
        public IActionResult GetCarList()
        {
            var cars = new List<string>
            {
                "Civic",
                "Accord",
                "CR-V",
                "Pilot",
                "Fit"
            };
            return Ok(cars);
        }
    }
}
