namespace Student_Application.DTOs.UserModel
{
    public class UserResponseModel
    {    
            public required string username { get; set; }
        public string password { get; set; } = string.Empty;
        public string message { get; set; } = string.Empty;
    }
    public class LoginUserResponse
    {
        public string message { get; set; } = string.Empty;
        public string Token { get; set; } = string.Empty; 
    }
}
