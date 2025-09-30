using Microsoft.EntityFrameworkCore;
using Student_Application.Data_Models;
using Student_Application.Dbcontext;
using Student_Application.DTOs.MessageResponse;
using Student_Application.DTOs.Student;
using Student_Application.Repository.IRepository;

namespace Student_Application.Repository.Repository
{
    public class StudentRepository : IStudentRepository
    {

        private readonly StudentDbcontext _context;
        private readonly IWebHostEnvironment _env;
        private readonly IHttpContextAccessor _http;
        public StudentRepository(StudentDbcontext context, IWebHostEnvironment env, IHttpContextAccessor http)
        {
            _context = context;
            _env = env;
            _http = http;
        }

        public async Task<MessageResponse> AddStudent(StudentRequestModel request)
        {
            if (request == null)
                
          return new MessageResponse 
          
          { message = "Invalid request" };

            string? photoPath = null;

            if (request.Photo != null)
            {
                var uploadsFolder = Path.Combine(_env.WebRootPath, "uploads");
                Directory.CreateDirectory(uploadsFolder);

                var fileName = Guid.NewGuid().ToString() + Path.GetExtension(request.Photo.FileName);
                var fullPath = Path.Combine(uploadsFolder, fileName);

                using (var stream = new FileStream(fullPath, FileMode.Create))
                {
                    await request.Photo.CopyToAsync(stream);
                }

                photoPath = "/uploads/" + fileName;
            }

            var student = new Student
            {
                Name = request.StudentName,
                ClassId = request.ClassId,
                Age = request.Age,
                Activities = request.Activities,
                CreatedByUserId = GetCurrentUserId(),
                PhotoPath = photoPath
            };

            _context.Students.Add(student);
            await _context.SaveChangesAsync();

            return new MessageResponse
            {
                message = "Student added successfully",
            };
        }
        public async Task<MessageResponse> DeleteStudent(int Id)
        {
            var user = await _context.Students.Where(x => x.StudentId == Id).FirstOrDefaultAsync();

            if (user is not null)
            {
                user.IsDeleted = true;

                if (!string.IsNullOrEmpty(user.PhotoPath))
                {
                    var fullPath = Path.Combine(_env.WebRootPath, user.PhotoPath.TrimStart('/'));
                    if (File.Exists(fullPath))
                    {
                        File.Delete(fullPath);
                    }
                }

                var auditLog = new AuditLog
                {
                    UserId = GetCurrentUserId(),
                    ActionType = "Delete",
                    StudentId = user.StudentId,
                    Timestamp = DateTime.UtcNow,
                };
                _context.AuditLogs.Add(auditLog);
                await _context.SaveChangesAsync();
                return new MessageResponse {
                    message = "Student Deleted successfully"
                };
            }
            return new MessageResponse
            {
                message = "Request not found"
            };
        }




        public async Task<MessageResponse> UpdateStudent(StudentRequestModel request)
        {
            var student = await _context.Students.FirstOrDefaultAsync(x => x.StudentId == request.StudentId && x.IsDeleted != true);

            if (student == null)
                return new MessageResponse { message = "Student not found" };
            student.Name = request.StudentName;
            student.Age = request.Age;
            student.ClassId = request.ClassId;
            student.Activities = request.Activities;
            student.CreatedByUserId = GetCurrentUserId();

            
            if (request.Photo != null)
            {
                if (!string.IsNullOrEmpty(student.PhotoPath))
                {
                    var oldPath = Path.Combine(_env.WebRootPath, student.PhotoPath.TrimStart('/'));
                    if (File.Exists(oldPath))
                        File.Delete(oldPath);
                }
                var uploadsFolder = Path.Combine(_env.WebRootPath, "uploads");
                Directory.CreateDirectory(uploadsFolder);

                var fileName = Guid.NewGuid().ToString() + Path.GetExtension(request.Photo.FileName);
                var fullPath = Path.Combine(uploadsFolder, fileName);

                using (var stream = new FileStream(fullPath, FileMode.Create))
                {
                    await request.Photo.CopyToAsync(stream);
                }

                student.PhotoPath = "/uploads/" + fileName;
            }
            _context.Update(student);


            var auditLog = new AuditLog
            {
                UserId = GetCurrentUserId(),
                ActionType = "Update",
                StudentId = student.StudentId,
                Timestamp = DateTime.UtcNow,
            };
            _context.AuditLogs.Add(auditLog);
            await _context.SaveChangesAsync();

            return new MessageResponse { message = "Student updated successfully" };
        }

        public async Task<List<StudentResponseModel>> GetAllStudents()
        {
            var students = await _context.Students
     .Where(s => !s.IsDeleted)
     .Select(s => new StudentResponseModel
     {
         StudentId = s.StudentId,
         StudentName = s.Name,
         Age = s.Age,
         Activities = s.Activities,
         PhotoPath = s.PhotoPath,
         CreatedByUserId = s.CreatedByUserId,
         ClassId = s.ClassId,
         ClassName = _context.Classes
                      .Where(c => c.ClassId == s.ClassId && !c.IsDeleted)
                      .Select(c => c.ClassName)
                      .FirstOrDefault()
     })
     .ToListAsync();
            return students;
        }


        private int GetCurrentUserId()
        {
            var userId = _http.HttpContext?.User?
                .FindFirst("uid") ?? throw new UnauthorizedAccessException("User not authenticated");

            return int.Parse(userId.Value);
        }

    }
}
