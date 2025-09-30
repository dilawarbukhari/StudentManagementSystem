using Student_Application.DTOs.MessageResponse;
using Student_Application.DTOs.Student;

namespace Student_Application.Repository.IRepository
{
    public interface IStudentRepository
    {
        Task<MessageResponse> AddStudent(StudentRequestModel request);
        Task<MessageResponse> UpdateStudent(StudentRequestModel request);
        Task<MessageResponse> DeleteStudent(int Id);
        Task<List<StudentResponseModel>> GetAllStudents();
    }
}
