using CoreWebAPI.Filters;
using Infrastructor;
using Infrastructor.Models;
using Microsoft.AspNetCore.Mvc;

namespace CoreWebAPI.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class WeatherForecastController : ControllerBase
    {
        private static readonly string[] Summaries = new[]
        {
            "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
        };

        private readonly ILogger<WeatherForecastController> _logger;

        IntegrateDbContext _context;
        LogNLBigINTRepo repo;

        public WeatherForecastController(ILogger<WeatherForecastController> logger, IntegrateDbContext context, LogNLBigINTRepo repo)
        {
            _logger = logger;
            _context = context;
            this.repo = repo;   
        }

        [HttpGet(Name = "GetWeatherForecast")]
        public IEnumerable<WeatherForecast> Get()
        {
            int temperatureC = _context.LogNlbigInts.Where(x => x.LogId == 74).Select(x => x.OrderId).First();
            return Enumerable.Range(1, 5).Select(index => new WeatherForecast
            (
                DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
                Summaries[Random.Shared.Next(Summaries.Length)], temperatureC
            ))
            .ToArray();
        }

        [LogActionFilter]
        [HttpGet("GetLogNLBigINT")]
        public long GetLogNLBigINT()
        {
            return repo.GetOrderIdByLogId(74);
        }
    }
}
