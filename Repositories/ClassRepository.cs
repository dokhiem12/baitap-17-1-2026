using Microsoft.EntityFrameworkCore;
using StudentManagement.Data;
using StudentManagement.Models;

namespace StudentManagement.Repositories
{
    public interface IClassRepository : IRepository<Class>
    {
        Task<Class> GetClassWithStudentsAsync(int id);
    }

    public class ClassRepository : Repository<Class>, IClassRepository
    {
        private readonly ApplicationDbContext _dbContext;

        public ClassRepository(ApplicationDbContext context) : base(context)
        {
            _dbContext = context;
        }

        public async Task<Class> GetClassWithStudentsAsync(int id)
        {
            return await Task.FromResult(
                _dbContext.Classes
                    .Where(c => c.Id == id)
                    .Include(c => c.Students)
                    .FirstOrDefault()
            );
        }
    }
}
