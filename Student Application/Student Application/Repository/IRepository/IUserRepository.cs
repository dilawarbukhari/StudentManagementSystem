using Student_Application.Data_Models;
using Student_Application.DTOs.UserModel;

namespace Student_Application.Repository.IRepository
{
    public interface IUserRepository
    {
        Task<UserResponseModel> RegisterUser(RegisterUserRequest req);
        Task<LoginUserResponse> LoginUser(LoginUserRequest req);
    }
}
