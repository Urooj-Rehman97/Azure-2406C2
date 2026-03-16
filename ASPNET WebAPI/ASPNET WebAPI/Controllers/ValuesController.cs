using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ASPNET_WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ValuesController : ControllerBase
    {
        public List<string> courses = new List<string>
        {
            "Angular",
            "SQL SERVER",
            "C#",
            "ASP.NET",
            "Azure"
        };

        [HttpGet]
        public List<string> getCourses()
        {
            return courses;
        }

        [HttpGet("{id}")]
        public string getCoursesById(int id)
        {
            return courses.ElementAt(id);
        }
    }
}
