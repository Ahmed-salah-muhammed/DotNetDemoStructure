using ITISystem.Models;
using ITISystem.Repository.GenericRepository;

namespace ITISystem.Repository.TraineeRepos
{
    public interface ITraineeRepo : IRepository<CrsResult>
    {

        CrsResult displayTraineeStatus(Guid TraId, Guid crsId);
        
    }
}
