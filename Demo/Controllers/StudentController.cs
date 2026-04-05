using Demo.Model;
using Demo.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Demo.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class StudentController : ControllerBase
    {
        private readonly IStudentService _service;

        public StudentController(IStudentService service)
        {
            _service = service;
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> GetAll()
            => Ok(await _service.GetAllStudents());

        [HttpPost]
        public async Task<IActionResult> Create(Student student)
            => Ok(await _service.CreateStudent(student));

        [Authorize]
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Student student)
        {
            var result = await _service.UpdateStudent(id, student);
            if (!result) return NotFound();
            return Ok("Updated successfully");
        }

        [Authorize]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _service.DeleteStudent(id);
            if (!result) return NotFound();
            return Ok("Deleted successfully");
        }
    }
}
