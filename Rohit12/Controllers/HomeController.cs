using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Rohit12.Models;
using Rohit12.Repositories;
using System.Data;
using System.Diagnostics;

namespace Rohit12.Controllers
{
    public class HomeController : Controller
    {
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly IRegistration _registerRepo;
        public HomeController(IRegistration registerRepo, IWebHostEnvironment webHostEnvironment)
        {
            _registerRepo = registerRepo;
            _webHostEnvironment = webHostEnvironment;
        }
        public IActionResult Index()
        {
            return View();
        }
        public async Task<IActionResult> Manage()
        {
            DataTable dt = await _registerRepo.GetRegisters();
            List<Register> result = new List<Register>();
            if(dt != null && dt.Rows.Count > 0)
            {
                result = dt.AsEnumerable().Select(s => new Register
                {
                    StudentID = Convert.ToInt32(s["S_StudentID"]),
                    StudentName = s["S_StudentName"]?.ToString(),
                    StudentEmail = s["S_Email"] == DBNull.Value ? null : s["S_Email"]?.ToString(),
                    StudentPhone = s["S_Mobile"]?.ToString(),
                    CoursesName = s["CoursesEnrolled"] == DBNull.Value ? null : s["CoursesEnrolled"]?.ToString()
                }).ToList();
            }
            return View(result);
        }
        public async Task<IActionResult> AddStudent()
        {
            LoadStudents();
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddStudent(Register objRegister, IFormFile image)
        {
            if (!ModelState.IsValid)
            {
                TempData["error"] = "Please fill all required fields.";
                return View(objRegister);
            }
            string? imageName = string.Empty;
            string? imagePath = string.Empty;
            try
            {
                if(image != null && image.Length > 0)
                {
                    string extension = Path.GetExtension(image.FileName).ToLowerInvariant();
                    string folderPath = Path.Combine(_webHostEnvironment.WebRootPath, "Images");
                    if (!Directory.Exists(folderPath))
                    {
                        Directory.CreateDirectory(folderPath);
                    }
                    imageName = Guid.NewGuid().ToString("N") + extension;
                    imagePath = Path.Combine(folderPath, imageName);
                    using(FileStream stream = new FileStream(imagePath, FileMode.Create))
                    {
                        await image.CopyToAsync(stream);
                    }
                }
                objRegister.StudentImage = imageName;
                int response = await _registerRepo.AddRegister(objRegister);
                if(response == 1)
                {
                    TempData["success"] = "Registration successfull!";
                    return RedirectToAction("Index");
                }
                if(imagePath != null && System.IO.File.Exists(imagePath))
                {
                    System.IO.File.Delete(imagePath);
                }
                TempData["error"] = response == -2 ? "The mobile number is already registered" : "Unable to register";
                LoadCourses();
                return View(objRegister);
            }
            catch(Exception ex)
            {
                if(imagePath != null && System.IO.File.Exists(imagePath))
                {
                    System.IO.File.Delete(imagePath);
                }
                TempData["error"] = "An error occurred while registering.";
                return View(objRegister);
            }
        }
        private async void LoadCourses()
        {
            DataTable dt = await _registerRepo.GetCourses();
            if(dt != null && dt.Rows.Count > 0)
            {
                ViewBag.Courses = dt.AsEnumerable().Select(s => new SelectListItem
                {
                    Value = s["C_CourseID"]?.ToString(),
                    Text = s["C_CourseName"]?.ToString()
                }).ToList();
            }
        }
        private async void LoadStudents()
        {
            DataTable dt = await _registerRepo.GetRegisters();
            if(dt != null && dt.Rows.Count > 0)
            {
                ViewBag.Students = dt.AsEnumerable().Select(s => new SelectListItem
                {
                    Value = s["S_StudentID"]?.ToString(),
                    Text = s["S_StudentName"]?.ToString()
                }).ToList();
            }
        }
        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
