using Microsoft.AspNetCore.Mvc;

namespace ZeroToApi.Controllers
{

    [ApiController]
    [Route("api")]

    public class WeatherForecastController : ControllerBase
    {[HttpGet("hello")]

        public string Hello()
        {
            return "Hello from Visual Studio Web API!";
        }
    }
}
