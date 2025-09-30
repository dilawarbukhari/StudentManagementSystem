using Student_Application.Data_Models;

namespace Student_Application.DTOs.Student
{
    public class StudentResponseModel
    {
        public int StudentId { get; set; }
        public string StudentName { get; set; } = string.Empty;
        public int Age { get; set; }
        public string? Activities { get; set; }
        public string? PhotoPath { get; set; }
        public int CreatedByUserId { get; set; }
        public int ClassId { get; set; }
        public string ClassName { get; set; } = string.Empty;
    }
}
