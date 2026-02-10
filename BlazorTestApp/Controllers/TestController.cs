using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BlazorTestApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TestController : ControllerBase
    {
        [HttpGet("HelloTest")]
        public Task<string> HelloTest()
        {
            return Task.FromResult("\"Hello from API\";");
        }
    }
}
