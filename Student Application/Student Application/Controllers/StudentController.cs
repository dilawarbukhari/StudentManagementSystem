using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Student_Application.DTOs.Student;
using Student_Application.Repository.IRepository;

namespace Student_Application.Controllers
{
    [Authorize]
    [Route("api/[controller]/[action]")]
   
    [ApiController]
    public class StudentController : ControllerBase
    {
        private readonly IStudentRepository _repository;

        public StudentController(IStudentRepository repository)
        {
            _repository = repository;
        }

        [HttpPost]
        public async Task<IActionResult> AddStudent(StudentRequestModel request)
        {
            if (ModelState.IsValid)
            {
                var response = await _repository.AddStudent(request);
                if (response != null)
                {
                    return Ok(response);
                }

            }
            return BadRequest();
        }


        [HttpPut]
        public async Task<IActionResult> UpdateStudent(StudentRequestModel request)
        {
            if (ModelState.IsValid)
            {
                var response = await _repository.UpdateStudent(request);
                if (response != null)
                {
                    return Ok(response);
                }

            }
            return BadRequest();
        }
        [HttpDelete]
        public async Task<IActionResult> DeleteStudent(int Id)
        {
            if (ModelState.IsValid)
            {
                var response = await _repository.DeleteStudent(Id);
                if (response is not null)
                {
                    return Ok(response);
                }
            }
            return BadRequest();
        }
        [HttpGet]
        public async Task<IActionResult> GetAllStudents()
        {
            if (ModelState.IsValid)
            {
                var response = await _repository.GetAllStudents();
                if (response is not null)
                {
                    return Ok(response);
                }
            }
            return BadRequest();
        }
    }
    }
