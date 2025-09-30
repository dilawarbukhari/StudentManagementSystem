using Microsoft.EntityFrameworkCore;
using Student_Application.Data_Models;
using Student_Application.Dbcontext;
using Student_Application.DTOs.ClassesModel;
using Student_Application.DTOs.MessageResponse;
using Student_Application.Repository.IRepository;

namespace Student_Application.Repository.Repository
{
    public class ClassRepository:IClassRepository
    {
        private readonly StudentDbcontext _context;
        public ClassRepository(StudentDbcontext context)
        {
            _context = context;
        }

        public async Task<MessageResponse> AddClass(ClassRequest request)
        {
            if (request is not null)
            {

                var add = new Class
                {
                    ClassName = request.ClassName,
                };
                _context.Classes.Add(add);
                await _context.SaveChangesAsync();
                return new MessageResponse
                {
                    message = "Class added successfully"

                };
            }
            return new MessageResponse
            {
                message = "request is empty"

            };
        }
        public async Task<MessageResponse> DeleteClass(int Id)
        {
            var check = await _context.Classes.Where(x => x.ClassId == Id).FirstOrDefaultAsync();
              if(check is not null)
            {
               check.IsDeleted = true;
                await _context.SaveChangesAsync();
                return new MessageResponse
                {
                    message = "Class deleted successsfully"

                };              
            }
            return new MessageResponse
            {
                message = "Request not found"

            };
        }
        public async Task<MessageResponse> UpdateClass(ClassRequest request)
        {
            var check = await _context.Classes.Where(x => x.ClassId == request.ClassId).FirstOrDefaultAsync();
            if (check is not null)
            {
                check.ClassName=request.ClassName;
                _context.Classes.Update(check);
                await _context.SaveChangesAsync();
                return new MessageResponse
                {
                    message = "Class updated successsfully"

                };

            }
            return new MessageResponse
            {
                message = "Request not found"

            };
        }
        public async Task<MessageResponse> GetAllClasses()
        {

            var response = await _context.Classes.Where(x => x.IsDeleted != true).ToListAsync();
            if (response.Count!=0)
            {
                return new MessageResponse
                {
                    Data = response
                };
            }
            return new MessageResponse
            {
                message = "No record found",
                Data= response
            };
        }  

    }
}
