using Microsoft.AspNetCore.Mvc;

namespace PracticeWebAPI.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class WeatherForecastController : ControllerBase
    {
        private static List<string> Summaries = new List<string>();
             



    private readonly ILogger<WeatherForecastController> _logger;




        public WeatherForecastController(ILogger<WeatherForecastController> logger)
        {
            _logger = logger;
            if (Summaries.Count() == 0)
            {
                Summaries.Add("Freezing");
                Summaries.Add("Bracing");
                Summaries.Add("Chilly");
                Summaries.Add("Cool");
                Summaries.Add("Mild");
                Summaries.Add("Warm");
                Summaries.Add("Balmy");
                Summaries.Add("Hot");
                Summaries.Add("Sweltering");
                Summaries.Add("Scorching");
            }

        }

        [HttpGet(Name = "GetWeatherForecast")]
        public IEnumerable<WeatherForecast> Get()
        {
            return Enumerable.Range(1, Summaries.Count()).Select(index => new WeatherForecast
            {
                Date = DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
                TemperatureC = Random.Shared.Next(-20, 55),
                Summary = Summaries[index-1]
            })
            .ToArray();
        }

        [HttpPost(Name = "SetWeatherForecast")]
        public IEnumerable<WeatherForecast> Post(string strCity)
        {
            if (!Summaries.Contains(strCity))
            {
                Summaries.Add(strCity);
            }

            return Enumerable.Range(1, Summaries.Count()).Select(index => new WeatherForecast
            {
                Date = DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
                TemperatureC = Random.Shared.Next(-20, 55),
                Summary = Summaries[index - 1]
            })
            .ToArray();
        }

        [HttpPut(Name = "PutWeatherForecast")]
        public IEnumerable<WeatherForecast> Put(string strCity, string strCityNew )
        {
            if (Summaries.Contains(strCity))
            {
                Summaries.Remove(strCity);
                Summaries.Add(strCityNew);

            }

            return Enumerable.Range(1, Summaries.Count()).Select(index => new WeatherForecast
            {
                Date = DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
                TemperatureC = Random.Shared.Next(-20, 55),
                Summary = Summaries[index - 1]
            })
            .ToArray();
        }


        [HttpDelete(Name = "DeleteWeatherForecast")]
        public IEnumerable<WeatherForecast> Delete(string strCity)
        {
            if (Summaries.Contains(strCity))
            {
                Summaries.Remove(strCity);
            }

            return Enumerable.Range(1, Summaries.Count()).Select(index => new WeatherForecast
            {
                Date = DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
                TemperatureC = Random.Shared.Next(-20, 55),
                Summary = Summaries[index - 1]
            })
            .ToArray();
        }




    }
}
