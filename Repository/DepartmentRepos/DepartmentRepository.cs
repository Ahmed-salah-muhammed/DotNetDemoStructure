using ITISystem.Data;
using ITISystem.Models;

namespace ITISystem.Repository.DepartmentRepos
{
    public class DepartmentRepository : IDepartmentRepo
    {

        private readonly AppDbContext _context;

        public DepartmentRepository(AppDbContext context)
        {
            _context = context;
        }
        public void Add(Department entity)
        {
            throw new NotImplementedException();
        }

        public void Delete(Guid id)
        {
            throw new NotImplementedException();
        }

        public List<Department> GetAll()
        {
            return _context.Departments.ToList();
        }

        public Department GetById(Guid id)
        {
            return _context.Departments.FirstOrDefault(e => e.DepartmentId == id);
        }

        public void Save()
        {
            _context.SaveChanges();
        }

        public void Update(Department entity)
        {
            throw new NotImplementedException();
        }
    }
}
