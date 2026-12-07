using AZippyFitness.Models;
using Microsoft.AspNetCore.Mvc;


// This module "CLASS ENROLLEE is coded by Akashkumar Patel for Week-6 Project

namespace AZippyFitness.Controllers
{
    public class ClassEnrolleeController : Controller
    {
        private readonly MemberDbContext _memberDbContext;
        public ClassEnrolleeController(MemberDbContext memberDbContext)
        {
            _memberDbContext = memberDbContext;
        }

        public IActionResult ListEnrollee()
        {
            var enrollee = (from e in _memberDbContext.ClassEnrollees
                            join c in _memberDbContext.ClassSessions on e.ClassSessionId equals c.ClassSessionId
                            join m in _memberDbContext.Members on e.MemberId equals m.MemberId
                            select new
                            {
                                
                                e.EnrolleeRegistrationId,
                                c.FitnessClass.FitnessClassTitle,
                                fullname=string.Join(" ",m.FirstName,m.LastName)

                            }).ToList();
            ViewBag.Enrollee = enrollee;
            return View();
        }

        [HttpGet]
        public IActionResult GetEnrolleebyId(int id)
        {
            ViewBag.Enrollee=(from e in _memberDbContext.ClassEnrollees 
                                 join c in _memberDbContext.ClassSessions on e.ClassSessionId equals c.ClassSessionId
                                 join m in _memberDbContext.Members on e.MemberId equals m.MemberId
                                 select new
                                 {
                                     e.EnrolleeRegistrationId,
                                     c.FitnessClass.FitnessClassTitle,
                                     fullname=string.Join(" ",m.FirstName,m.LastName)
                                 }).Where(x=>x.EnrolleeRegistrationId==id).FirstOrDefault();
           
            return View("Details");                                                                                                                                             
        }

        [HttpGet]
        public IActionResult Create()
        {
              var classSession = (from c in _memberDbContext.ClassSessions
                                  join f in _memberDbContext.FitnessClasses on c.FitnessClassId equals f.FitnessClassId
                                  select new
                                  {
                                      c.ClassSessionId,
                                      f.FitnessClassTitle
                                  }).ToList();
              var members = (from m in _memberDbContext.Members
                             select new
                             {
                                 m.MemberId,
                                 fullname = string.Join(" ", m.FirstName, m.LastName)
                             }).ToList();
              ViewBag.ClassSession = classSession;
              ViewBag.Members = members;
          
            return View();
        }

   

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(ClassEnrollee classEnrollee)
        {
            if(classEnrollee==null) return View("Create");
            if (ModelState.IsValid)
            {
                _memberDbContext.ClassEnrollees.Add(classEnrollee);
                _memberDbContext.SaveChanges();
                return RedirectToAction("ListEnrollee");
            }
            return View(classEnrollee);
        }

        [HttpGet]
        public IActionResult Edit(int? id)
                                                                                                                                                            
        {
            if (id == null) return NotFound();
            var enrollee = _memberDbContext.ClassEnrollees.Find(id);
            if(enrollee == null) return NotFound();
            else
            {
                // Get Record based on ID. Since the tables only contains foreign keys its releveant details
                // has been retireved and used as a reference for performing UPDATE operation.
                // In back-end it still updates the foreign key.

                var member = _memberDbContext.Members.Where(x => x.MemberId == enrollee.MemberId).ToList();
                var fitnessClassTitle=(from c in _memberDbContext.ClassSessions 
                                 join f in _memberDbContext.FitnessClasses on c.FitnessClassId equals f.FitnessClassId
                                 select new
                                 {
                                     c.ClassSessionId,
                                     f.FitnessClassTitle
                                 }).Where(x=>x.ClassSessionId ==enrollee.ClassSessionId).ToList();

                ViewBag.Members = (from m in member
                                   select new
                                   {
                                       m.MemberId,
                                       FullName = string.Join(" ", m.FirstName, m.LastName)

                                   }).ToList();
                ViewBag.FitnessClass = fitnessClassTitle;

                // Below Code Gets all the Members and Fitness Class Titles which can be used 
                // as a reference but in back-end it gets foreign key of that record.

                var classSessionList = (from c in _memberDbContext.ClassSessions
                                    join f in _memberDbContext.FitnessClasses on c.FitnessClassId equals f.FitnessClassId
                                    select new
                                    {
                                        c.ClassSessionId,
                                        f.FitnessClassTitle
                                    }).ToList();
                var membersList = (from m in _memberDbContext.Members
                               select new
                               {
                                   m.MemberId,
                                   fullname = string.Join(" ", m.FirstName, m.LastName)
                               }).ToList();
                ViewBag.ClassSessionList = classSessionList;
                ViewBag.MembersList = membersList;

            }
           
            return View(enrollee);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(ClassEnrollee classEnrollee)
        {
            if (ModelState.IsValid)
            {
                _memberDbContext.ClassEnrollees.Update(classEnrollee);
                _memberDbContext.SaveChanges();
                return RedirectToAction("ListEnrollee");
            }
            return View(classEnrollee);
        }

   
        [HttpPost,ActionName("Delete")]
        [ValidateAntiForgeryToken]  
        public IActionResult DeleteConfirmed(int id)
        {
            _memberDbContext.ClassEnrollees.Remove(_memberDbContext.ClassEnrollees.Find(id));
            _memberDbContext.SaveChanges();
            return RedirectToAction("ListEnrollee");
        }

     
    }
}
