using ITISystem.Data;
using ITISystem.Models;
using ITISystem.Models.ViewModels;
using ITISystem.Repository.CourseRepos;
using ITISystem.Repository.DepartmentRepos;
using ITISystem.Repository.InstructorRepos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json.Linq;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Nodes;

namespace ITISystem.Controllers
{
    public class CourseController : Controller
    {
        private readonly ICourseRepo _courseRepo;
        private readonly IDepartmentRepo _deptrepo;
        private readonly IInstructorRepo _instrepo;

        // don't create but ask
        public CourseController(ICourseRepo courseRepo, IDepartmentRepo deptrepo, IInstructorRepo instrepo) // ask about dependency "dependency injection" ((( DIP + IOC + DI )))
        {
            _courseRepo = courseRepo;
            _deptrepo = deptrepo;
            _instrepo = instrepo;
        }

        #region AllCourses
        public IActionResult AllCourses(string searchString)
        {

            List<Course> courses = _courseRepo.SearchCoursesWithDepartment(searchString);

            ViewData["CurrentFilter"] = searchString;

            return View("AllCourses", courses);

        }
        #endregion

        #region CourseDetails
        public IActionResult CourseDetails(Guid id)
        {
            Course course = _courseRepo.CourseDetailsWithDepartment(id);

            if (course == null)
                return NotFound();
            return View("CourseDetails", course);
        }
        #endregion

        #region AddCourse
        public IActionResult AddCourse()
        {
            addNewCoursesViewModel newCors = new();
            PopulateDropdowns(newCors);
            return View("AddCourse", newCors);
        }

        private void PopulateDropdowns(addNewCoursesViewModel vm)
        {
            vm.Department = _deptrepo.GetAll();
            vm.Instructors = _instrepo.GetAll();
        }
        #endregion

        #region saveToDB

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult saveToDB(addNewCoursesViewModel Cvm)
        {
            if (ModelState.IsValid)
            {
                Course cors = new()
                {
                    Name = Cvm.corsName,
                    Hours = Cvm.corsHours,
                    MinDegree = Cvm.corsMinDegree,
                    Degree = Cvm.corsDegree,
                    DepartmentId = Cvm.DepartmentId,
                };
                _courseRepo.Add(cors);
                _courseRepo.Save();

                return RedirectToAction(actionName: "AllCourses", controllerName: "Course");
            }

            PopulateDropdowns(Cvm);
            return View("AddCourse", Cvm);
        }
        #endregion

        #region checkHours
        public IActionResult checkHours(int corsHours)
        {
            if (corsHours % 3 == 0)
            {
                return Json(true);
            }
            return Json(false);
        }
        #endregion

    }
}

