namespace Student_Application.DTOs.UserModel
{
    public class RegisterUserRequest
    {
        public required string username {get; set;}
        public required string password {get; set;}
        public string confirmpassword { get; set; } = string.Empty;
    }

        public class LoginUserRequest
    {
        public required string username { get; set; }
        public required string password { get; set; }
    }

}
