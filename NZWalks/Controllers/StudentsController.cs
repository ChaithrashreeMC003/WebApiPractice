using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace NZWalks.Controllers
{
    //https://localhost:7241/api/students
    [Route("api/[controller]")]
    [ApiController]
    public class StudentsController : ControllerBase
    {
        // GET: api/Students
        [HttpGet]
        public IActionResult GetAllStudents()
        {
            var students = new List<string> { "John", "Jane", "Jack" };
            return Ok(students);
        }
    }
}
