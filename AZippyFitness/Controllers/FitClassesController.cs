using AZippyFitness.Models;
using Microsoft.AspNetCore.Mvc;

namespace AZippyFitness.Controllers
{
    
    public class FitClassesController : Controller
    {


        public IActionResult Index()
        {
            List<FitClass>? courses = new List<FitClass>();
            for (int i = 0; i < 15; i++)
            {
                courses.Add(new FitClass
                {
                    ClassNumber = i,
                    ClassTitle = Enum.GetName(typeof(FitClass.CourseList), i),
                    ClassFee = 40+10*i/2
                });
            }
             
            ViewBag.courseList=courses;
            return View();
        }
      
        public IActionResult MyClasses(int? id=0)
        {
            ViewData["memberID"] = id;
            return View();
        }
        public IActionResult Enroll(int? id=0, int? classID=0)
        {
            ViewBag.memberID = id;
            ViewBag.classID = classID;
            return View();
        }
        public IActionResult Withdraw()
        {
            return View();
        }


    }
}
