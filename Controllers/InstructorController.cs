using ITISystem.Controllers;
using ITISystem.Data;
using ITISystem.Models;
using ITISystem.Repository;
using ITISystem.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;


namespace ITISystem.Controllers
{
    
    public class InstructorController : Controller
    {
        //private readonly IInstructorRepo _instRepo;
        //private readonly ICourseRepo _courseRepo;
        private readonly IWebHostEnvironment _webHostEnvironment; // Web hosting environment definition


        //public InstructorController(IInstructorRepo instRepo, ICourseRepo courseRepo, IWebHostEnvironment webHostEnvironment)
        //{
        //    _instRepo = instRepo;
        //    _courseRepo = courseRepo;
        //    _webHostEnvironment = webHostEnvironment;
        //}

        private readonly AppDbContext _context;

        // Inject IWebHostEnvironment inside the Constructor
        public InstructorController(AppDbContext context, IWebHostEnvironment webHostEnvironment)
        {
            _context = context;
            _webHostEnvironment = webHostEnvironment;
        }

        // GET: /Instructor/Index
        #region Index
        public IActionResult Index()
        {
            List<Instructor> instructors = _context.Instructors
                .Include(i => i.Department).Include(i=>i.Courses)
                .ToList();

            return View("Index",instructors);
        }
        #endregion

        // GET: /Instructor/Details/5
        #region Details
        public IActionResult Details(Guid id)
        {
            Instructor instructor = _context.Instructors
                .Include(i => i.Department)
                .Include(i => i.Courses)
                .FirstOrDefault(i => i.InstructorId == id);
                
            if (instructor == null)
                return NotFound();

            return View("Details",instructor);
        }
        #endregion

        #region addInstructors
        public IActionResult addInstructors()
        {
            List<Department> dept = _context.Departments.ToList();
            List<Course> course = _context.Courses.ToList();

            addnewinsmodelview viewmodel = new()
            {
                Department = dept,
                Courses = course
            };

            return View("addInstructors", viewmodel);
        }
        #endregion

        #region addToDB
        [HttpPost]
        [ValidateAntiForgeryToken] // For form security 
        public async Task<IActionResult> addToDB(addnewinsmodelview vm, IFormFile clientFile)
        {
            if (clientFile != null && clientFile.Length > 0)
            {
                string wwwRootPath = _webHostEnvironment.WebRootPath;
                string imagesFolder = Path.Combine(wwwRootPath, "Images");

                if (!Directory.Exists(imagesFolder))
                {
                    Directory.CreateDirectory(imagesFolder);
                }

                string uniqueFileName = Guid.NewGuid().ToString() + "_" + Path.GetFileName(clientFile.FileName);

                string filePath = Path.Combine(imagesFolder, uniqueFileName);

                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    await clientFile.CopyToAsync(fileStream);
                }

                vm.ImageURl = "/Images/" + uniqueFileName;
            }
            else
            {
                vm.ImageURl = "/Images/default-avatar.png";
            }

            Instructor instructor = new()
            {
                Name = vm.instName,
                Address = vm.instAddress,
                Salary = vm.instSalary,
                ImageURl = vm.ImageURl,
                DepartmentId = vm.DepartmentId,
                CourseId = vm.CourseId
            };
            
            _context.Instructors.Add(instructor);
            await _context.SaveChangesAsync();

            return RedirectToAction(actionName: "Index", controllerName: "Instructor");
        }
        #endregion


        #region Edit

        public IActionResult Edit(Guid id)
        {
                // // // // // collect
            Instructor instModel = _context.Instructors.FirstOrDefault(s => s.InstructorId == id);
            List<Department> deptsList = _context.Departments.ToList();
            List<Course> corsList = _context.Courses.ToList();

            if (instModel == null)
            {
                return NotFound();
            }

            // // // // // declare and map
            addnewinsmodelview insvm = new()
            {
                InstructorId = instModel.InstructorId,
                instName = instModel.Name,
                Department = deptsList,
                instAddress = instModel.Address,
                instSalary = instModel.Salary,
                DepartmentId = instModel.DepartmentId,
                CourseId = instModel.CourseId,
                Courses = corsList
            };

            // // // // // return
            return View("Edit", insvm);

        }
        #endregion

        #region SaveEdits
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SaveEdits(addnewinsmodelview instFromReq)
        {
            if (!string.IsNullOrWhiteSpace(instFromReq.instName))
            {
                Instructor instFromDb = _context.Instructors.FirstOrDefault(i => i.InstructorId == instFromReq.InstructorId);

                if (instFromDb == null)
                {
                    return NotFound();
                }

                instFromDb.Name = instFromReq.instName;
                instFromDb.Salary = instFromReq.instSalary;
                instFromDb.Address = instFromReq.instAddress;
                instFromDb.DepartmentId = instFromReq.DepartmentId;
                instFromDb.CourseId = instFromReq.CourseId;

                _context.SaveChanges();

                return RedirectToAction(actionName: "Index", controllerName: "Instructor");
            }

            instFromReq.Department = _context.Departments.ToList();
            instFromReq.Courses = _context.Courses.ToList();

            return View("Edit", instFromReq);
        }
        #endregion
    }
}
