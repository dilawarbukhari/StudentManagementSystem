using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Student_Application.Data_Models;
using Student_Application.Dbcontext;
using Student_Application.DTOs.UserModel;
using Student_Application.Repository.IRepository;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Student_Application.Repository.Repository
{
    public class UserRepository:IUserRepository
    {
        private readonly StudentDbcontext _context;
        private readonly IConfiguration _config;

        public UserRepository(StudentDbcontext context, IConfiguration config)
        {
            _context = context;
            _config = config;
        }
        public async Task<UserResponseModel> RegisterUser(RegisterUserRequest req)
        {

            if (req.password != req.confirmpassword)
            {
                return new UserResponseModel
                {
                    username = req.username,
                    message = "Password and Confirm Password do not match"
                };
            }
            if (await _context.Users.AnyAsync(u => u.Username == req.username))
                return new UserResponseModel
                {
                    username = req.username,
                    message = " Username already exists"
                };

            var user = new User
            {
                Username = req.username,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(req.password)
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            return new UserResponseModel
            {
                username = req.username,
                message = " Username successfully added"
            };
        }
        public async Task<LoginUserResponse> LoginUser(LoginUserRequest req)
        {
          
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Username == req.username);
            if (user is null)

                return new LoginUserResponse
                {
                    message = "User not Found"
                };

            if (!BCrypt.Net.BCrypt.Verify(req.password, user.PasswordHash))
                return new LoginUserResponse
                {
                    message = "Password is incorrect"
                };

            return new LoginUserResponse {

                message= "Login successfully",
                Token = GenerateJwtToken(user)
            };
        }


        private string GenerateJwtToken(User user)
        {
            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.Username),
                new Claim("uid", user.UserId.ToString()),
                new Claim(ClaimTypes.Role, user.Role)
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(int.Parse(_config["Jwt:ExpiresMinutes"] ?? "120")),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
