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
        private readonly IRegistration _registerRepo;
        public HomeController(IRegistration registerRepo)
        {
            _registerRepo = registerRepo;
        }
        public IActionResult Index()
        {
            return View();
        }
        public async Task<IActionResult> Manage()
        {
            return View();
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
                ViewBag.Students = dt.AsEnumerable().Select(s => new Register
                {
                    StudentID = Convert.ToInt32(s["S_StudentID"]),
                    StudentName = s["S_StudentName"]?.ToString(),
                    StudentEmail = s["S_Email"] == DBNull.Value ? null : s["S_Email"]?.ToString(),
                    StudentPhone = s["S_Mobile"]?.ToString(),
                    CoursesName = s["CoursesEnrolled"] == DBNull.Value ? null : s["CoursesEnrolled"]?.ToString()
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
