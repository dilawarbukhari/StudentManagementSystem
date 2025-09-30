using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Student_Application.Dbcontext;
using Student_Application.DTOs.ClassesModel;
using Student_Application.Repository.IRepository;

namespace Student_Application.Controllers
{
    [Authorize]
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class ClassController : ControllerBase
    {
        private readonly StudentDbcontext _context;
        private readonly IClassRepository _repository;
        public ClassController(StudentDbcontext context ,IClassRepository repository)
        {
            _context=context;
            _repository=repository;
        }

        [HttpPost]
        public async Task<IActionResult> AddClass (ClassRequest request)
        {
            if (ModelState.IsValid)
            {
                var response = await _repository.AddClass(request);
                if (response is not null)
                {
                    return Ok(response);
                }
            }
            return BadRequest(); 
        }

        [HttpPut]
        public async Task<IActionResult> UpdateClass(ClassRequest request)
        {
            if (ModelState.IsValid)
            {
                var response = await _repository.UpdateClass(request);
                if (response is not null)
                {
                    return Ok(response);
                }
            }
            return BadRequest();
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteClass(int Id)
        {
            if (ModelState.IsValid)
            {
                var response = await _repository.DeleteClass(Id);
                if (response is not null)
                {
                    return Ok(response);
                }
            }
            return BadRequest();
        }

        [HttpGet]
        public async Task<IActionResult> GetAllClasses()
        {
            if (ModelState.IsValid)
            {
                var response = await _repository.GetAllClasses();
                if (response is not null)
                {
                    return Ok(response);
                }
            }
            return BadRequest();
        }
    }
}
