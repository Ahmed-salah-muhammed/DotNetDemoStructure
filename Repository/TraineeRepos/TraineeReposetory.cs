using ITISystem.Data;
using ITISystem.Models;
using ITISystem.Models.ViewModels;
using ITISystem.Repository.GenericRepository;
using Microsoft.EntityFrameworkCore;

namespace ITISystem.Repository.TraineeRepos
{
    public class TraineeReposetory : ITraineeRepo
    {
        private readonly AppDbContext _context;
        public TraineeReposetory(AppDbContext context)
        {
            _context = context;
        }

        public void Add(CrsResult entity)
        {
            throw new NotImplementedException();
        }

        public void Delete(Guid id)
        {
            throw new NotImplementedException();
        }

        public CrsResult displayTraineeStatus(Guid TraId, Guid crsId)
        {
            var traineeCourse = _context.CrsResults
            .Include(tc => tc.Trainee)
            .Include(tc => tc.Course)
            .FirstOrDefault(tc => tc.TraineeId == TraId && tc.CourseId == crsId);

            return traineeCourse;
        }

        public List<CrsResult> GetAll()
        {
            throw new NotImplementedException();
        }

        public CrsResult GetById(Guid id)
        {
            throw new NotImplementedException();
        }

        public void Save()
        {
            throw new NotImplementedException();
        }

        public void Update(CrsResult entity)
        {
            throw new NotImplementedException();
        }
    }
}
