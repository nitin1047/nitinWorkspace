using Infrastructor;

namespace CoreWebAPI
{
    public class WeatherForecast
    {
        private int temperatureC;
        private int temperatureF;
        private DateOnly date;
        private string? summary;

        public WeatherForecast(DateOnly date, string? summary, int temperatureC)
        {
            this.Date = date;
            this.Summary = summary;
            this.temperatureC = temperatureC;    
        }

        public DateOnly Date { get; set; }

        public int TemperatureC 
        {
            get; set;
        }

        public int TemperatureF 
        { 
            get 
            { 
                return 32 + (int)(this.temperatureC / 0.5556);
            }
        }

        public string? Summary { get; set; }
    }
}
