using ITISystem.Data;
using ITISystem.Models;
using ITISystem.Models.ViewModels;
using ITISystem.Repository.CourseRepos;
using ITISystem.Repository.GenericRepository;
using ITISystem.Repository.InstructorRepos;
using ITISystem.Repository.TraineeRepos;
using Microsoft.AspNetCore.Mvc;

namespace ITISystem.Controllers
{
    public class TraineeController : Controller
    {
        private readonly ITraineeRepo _TraineeRepo;

        public TraineeController( ITraineeRepo traineeRepo)
        {
            _TraineeRepo = traineeRepo;
        }

        [Route("Result/{TraId:guid}/{crsId:guid}")]
        public IActionResult Result(Guid TraId, Guid crsId)
        {
            var traineeCourse = _TraineeRepo.displayTraineeStatus(TraId, crsId);

            if (traineeCourse == null)
            {
                return NotFound("Data not found.");
            }

            var viewModel = new TraineeStatusViewModel
            {
                TraineeName = traineeCourse.Trainee.Name,
                CourseName = traineeCourse.Course.Name,
                Grade = traineeCourse.Degree,
                minGrade = traineeCourse.Course.MinDegree
            };

            if (traineeCourse.Degree >= traineeCourse.Course.MinDegree)
            {
                viewModel.Status = "Passed";
                viewModel.Color = "success";
            }
            else
            {
                viewModel.Status = "Failed";
                viewModel.Color = "danger";
            }
            return View("Result", viewModel);
        }

    }
}
