using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ApiFirstPractice.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        [HttpGet("GetAllStudent")]
        public IActionResult GetAllStudent()
        {
            string[] studentName = new string[]{ "John", "Jane", "Jack", "Jill" };
            return Ok(studentName);
        }
    }
}
