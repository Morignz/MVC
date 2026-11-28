using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using PortfolioConflict.Models;

namespace PortfolioConflict.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

<<<<<<< HEAD
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        public IActionResult Portfolio()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
=======
    public IActionResult Portfolio()
    {
        var portfolio = new PortfolioModel
        {
            FullName = "Gonzalo Rimo III",
            DegreeProgram = "Bachelor of Science in Computer Science",
            Description = "I am a student who is always willing to learn and try new things. I enjoy improving my skills, working on different projects, and learning from my experiences. I may not know everything yet, but I am always doing my best to improve and become better.",

            Skills = new List<string>
            {
                "HTML", "CSS",
                "JavaScript", "Java",
                "C", "C#",
                "C++", "Python"
            }
        };

        return View(portfolio);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
>>>>>>> main
    }
}
