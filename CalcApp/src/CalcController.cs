using Microsoft.AspNetCore.Mvc;

public class CalcResultDto
{
    public int Result { get; set; }
}
namespace CalcApp.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class CalcController : ControllerBase
    {
        [HttpGet("add")]
        public IActionResult Add(int x, int y)
        {
            var result = x + y;
            return Ok(new CalcResultDto{Result = x + y});
        }
    }
}
