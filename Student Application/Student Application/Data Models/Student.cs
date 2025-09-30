using System.ComponentModel.DataAnnotations;

namespace Student_Application.Data_Models
{
        public class Student
        {
            [Key]
            public int StudentId { get; set; }
            public string Name { get; set; } = string.Empty;
            public int ClassId { get; set; }
            public int Age { get; set; }
            public string? PhotoPath { get; set; }
            public string? Activities { get; set; }
            public int CreatedByUserId { get; set; }
            public bool IsDeleted { get; set; } = false;

        }
}
