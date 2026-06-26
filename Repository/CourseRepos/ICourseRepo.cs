using ITISystem.Models;
using ITISystem.Repository.GenericRepository;
namespace ITISystem.Repository.CourseRepos
{
    public interface ICourseRepo : IRepository<Course>
    {
        List<Course> SearchCoursesWithDepartment(string searchString);
        Course CourseDetailsWithDepartment(Guid id);
    }
}
