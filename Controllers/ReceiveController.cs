using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace TestLogging.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReceiveController(ILogger<ReceiveController> logger) : ControllerBase
    {
        [HttpGet]
        public IActionResult PostAndGet([FromQuery]string? firstName,[FromQuery] string secondName)
        {
            Console.WriteLine("endpoint hit");
            var fullName = firstName + " " + secondName;

            logger.LogInformation($"User {firstName} {secondName} entered");
            logger.LogInformation(
                    "User {firstName} {secondName} entered",
                    firstName,
                    secondName
                );
            
            if(string.IsNullOrWhiteSpace(firstName))
            {
                logger.LogError($"{firstName} is missing", firstName);
                throw new Exception("forced expection");
            }

           
            return Ok(new
            {
                name = fullName
            });
        }
    }
}
