using Microsoft.AspNetCore.Mvc;
using MultiModelDemo.Models;
using MultiModelDemo.ViewModels;
using System.Diagnostics;

namespace MultiModelDemo.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        private readonly StudentInfoDbContext context;
        public HomeController(ILogger<HomeController> logger, StudentInfoDbContext context)
        {
            _logger = logger;
            this.context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> Search(int? id)
        {
            if(id != null)
            {
                CourseWiseStudent cws = new CourseWiseStudent();
                cws.crsDetails = await context.Courses.FindAsync(id);
                if (cws.crsDetails != null) {
                    cws.stdDetails = context.Students.Where(x => x.StuCourseId == id).ToList();
                    return View(cws);
                }
                else
                {
                    TempData["error"] = "Invalid Course ID";
                    return RedirectToAction("Index");
                }
                
            }
            else
            {
                TempData["error"] = "Plaease Provide Course ID to Search...";
                return RedirectToAction("Index");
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
