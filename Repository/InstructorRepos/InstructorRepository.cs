using ITISystem.Data;
using ITISystem.Models;
using Microsoft.EntityFrameworkCore;

namespace ITISystem.Repository.InstructorRepos
{
    public class InstructorRepository : IInstructorRepo
    {

        private readonly AppDbContext _context;

        public InstructorRepository(AppDbContext context)
        {
            _context = context;
        }

        // CRUD operations
        public List<Instructor> GetAll()
        {
            return _context.Instructors.ToList();
        }

        public Instructor GetById(Guid id)
        {
            return _context.Instructors.FirstOrDefault(e => e.InstructorId == id);
        }

        public void Add(Instructor entity)
        {
            _context.Instructors.Add(entity);
        }

        // فيها شغل شويه
        public void Update(Instructor entitiy)
        {

            Instructor intFromDb = GetById(entitiy.InstructorId);

            intFromDb.Name = entitiy.Name;
            intFromDb.Address = entitiy.Address;
            intFromDb.ImageURl = entitiy.ImageURl;
            intFromDb.DepartmentId = entitiy.DepartmentId;
            intFromDb.CourseId = entitiy.CourseId;

        }

        public void Delete(Guid id)
        {
            Instructor inst = GetById(id);
            _context.Instructors.Remove(inst);

        }

        public void Save()
        {
            _context.SaveChanges();
        }

    }
}
