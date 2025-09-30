using System.ComponentModel.DataAnnotations;

namespace Student_Application.Data_Models
{
    public class User
    {
        [Key]
        public int UserId { get; set; }
        public string Username { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string Role { get; set; } = "Admin";
        public bool IsDeleted { get; set; } = false;
    }
}
