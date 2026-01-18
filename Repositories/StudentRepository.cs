using Microsoft.EntityFrameworkCore;
using StudentManagement.Data;
using StudentManagement.Models;

namespace StudentManagement.Repositories
{
    public interface IStudentRepository : IRepository<Student>
    {
        Task<Student> GetStudentWithClassAsync(int id);
        Task<IEnumerable<Student>> GetStudentsByClassAsync(int classId);
    }

    public class StudentRepository : Repository<Student>, IStudentRepository
    {
        private readonly ApplicationDbContext _dbContext;

        public StudentRepository(ApplicationDbContext context) : base(context)
        {
            _dbContext = context;
        }

        public async Task<Student> GetStudentWithClassAsync(int id)
        {
            return await Task.FromResult(
                _dbContext.Students
                    .Where(s => s.Id == id)
                    .Include(s => s.Class)
                    .FirstOrDefault()
            );
        }

        public async Task<IEnumerable<Student>> GetStudentsByClassAsync(int classId)
        {
            return await Task.FromResult(
                _dbContext.Students
                    .Where(s => s.ClassId == classId)
                    .Include(s => s.Class)
                    .ToList()
            );
        }
    }
}
