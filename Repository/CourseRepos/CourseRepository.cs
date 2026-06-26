using ITISystem.Data;
using ITISystem.Models;
using Microsoft.EntityFrameworkCore;

namespace ITISystem.Repository.CourseRepos
{
    public class CourseRepository : ICourseRepo
    {

        private readonly AppDbContext _context;
        public CourseRepository(AppDbContext context)
        {
            _context = context;
        }

        public void Add(Course entity)
        {
            _context.Courses.Add(entity);
        }

        public Course CourseDetailsWithDepartment(Guid id)
        {
            return _context.Courses
        .Include(c => c.Department)
        .FirstOrDefault(c => c.CourseId == id);
        }

        public void Delete(Guid id)
        {
            Course cors = GetById(id);
            _context.Courses.Remove(cors);
        }

        public List<Course> GetAll()
        {
            return _context.Courses.ToList();
        }

        public Course GetById(Guid id)
        {
            return _context.Courses.FirstOrDefault(e => e.CourseId == id);
        }

        public void Save()
        {
            _context.SaveChanges();
        }

        public List<Course> SearchCoursesWithDepartment(string searchString)
        {
            var coursesQuery = _context.Courses.Include(c => c.Department).AsQueryable();

            if (!string.IsNullOrEmpty(searchString))
            {
                var nameQuery = coursesQuery.Where(c => c.Name.Contains(searchString));

                if (int.TryParse(searchString, out int degreeValue))
                {
                    coursesQuery = coursesQuery.Where(c => c.Name.Contains(searchString) || c.Degree == degreeValue);
                }
                else
                {
                    coursesQuery = nameQuery;
                }
            }

            return coursesQuery.ToList();
        }

        public void Update(Course entity)
        {
            Course coursefromDb = GetById(entity.CourseId);

            coursefromDb.Degree = entity.Degree;
            coursefromDb.MinDegree = entity.MinDegree;
            coursefromDb.Name = entity.Name;
            coursefromDb.Department = entity.Department;
            coursefromDb.DepartmentId = entity.DepartmentId;
            coursefromDb.Hours = entity.Hours;
            coursefromDb.Instructors = entity.Instructors;
        }
    }
}
