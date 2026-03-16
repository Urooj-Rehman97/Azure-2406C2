using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        private readonly CrudApi2406c2Context db;

        public StudentController(CrudApi2406c2Context db)
        {
            this.db = db;
        }
        //Fetch data API
        [HttpGet]

        public async Task<ActionResult<List<Student>>> GetStudents()
        {
            var data = await db.Students.ToListAsync();
            return Ok(data);
        }
        //Insert data API

        [HttpPost]

        public async Task<ActionResult<Student>> insertStudent(Student std)
        {
            await db.Students.AddAsync(std);
            await db.SaveChangesAsync();
            return Ok(std);
        }

        //FetchById API

        [HttpGet("{id}")]

        public async Task<ActionResult<Student>> getById(int id)
        {
            var std = await db.Students.FindAsync(id);
            if(std == null)
            {
                return NotFound();
            }
            else
            {
                return Ok(std);
            }
        }

        //Update API

        [HttpPut ("{id}")]

        public async Task<ActionResult<Student>> updateStudent(Student std, int id)
        {
            std.Id = id;
            db.Entry(std).State = EntityState.Modified;
            await db.SaveChangesAsync();
            return Ok(std);
        }

        //Delete API

        [HttpDelete ("{id}")]

        public async Task<ActionResult<Student>> deleteStudent(int id)
        {
            var std = await db.Students.FindAsync(id);
            if(std == null)
            {
                return NotFound();
            }
            else
            {
                db.Students.Remove(std);
                await db.SaveChangesAsync();
                return Ok(std);
            }
        }



    }
}
