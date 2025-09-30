namespace Student_Application.DTOs.Student
{
    public class StudentRequestModel
    {
        public int StudentId { get; set; }
        public string StudentName { get; set; } =String.Empty;

        public int ClassId {get; set;}
        public int Age { get; set; }
        public IFormFile? Photo { get; set; }
        public string Activities { get; set; } = String.Empty;
        public int CreatedByUserId { get; set; }
    }
}
