using Student_Application.DTOs.ClassesModel;
using Student_Application.DTOs.MessageResponse;

namespace Student_Application.Repository.IRepository
{
    public interface IClassRepository
    {
        Task<MessageResponse> AddClass(ClassRequest request);
        Task<MessageResponse> DeleteClass(int Id);
        Task<MessageResponse> UpdateClass(ClassRequest request);
        Task<MessageResponse> GetAllClasses();
    }
}
