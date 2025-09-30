using Azure;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Student_Application.Dbcontext;
using Student_Application.DTOs.UserModel;
using Student_Application.Repository.IRepository;
using Student_Application.Repository.Repository;

namespace Student_Application.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserRepository _repository;
        private readonly StudentDbcontext _studentDbcontext;

        public UserController(IUserRepository repository, StudentDbcontext context)
        {

            _repository = repository;
            _studentDbcontext = context;
        }
        [HttpPost]
        public async Task<IActionResult> RegisterUser(RegisterUserRequest req)
        {
            if (ModelState.IsValid) { 
            var response = await _repository.RegisterUser(req);

            if (response is not null)
            {
                return Ok(response);
            }
            }
            return BadRequest();
        }


        [HttpPost]
        public async Task<IActionResult> LoginUser(LoginUserRequest req)
        {
            if (ModelState.IsValid)
            {
                var response = await _repository.LoginUser(req);

                if (response is not null)
                {
                    return Ok(response);
                    
                }
            }
            return Unauthorized();
        }
    }
}
