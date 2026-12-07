// Controller Created by Clarissa Ruiz

using AZippyFitness.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace AZippyFitness.Controllers
{
    public class FitnessClassController : Controller
    {

        private readonly MemberDbContext _cc;

        public FitnessClassController(MemberDbContext cc)
        {
            _cc = cc;
        }

        // GET: FitnessClassController
        public ActionResult Index()
        {
            var Fitnessclass = _cc.FitnessClasses.ToList();
            return View(Fitnessclass);
        }

        // GET: FitnessClassController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: FitnessClassController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(FitnessClass model)
        {
            _cc.Add(model);
            _cc.SaveChanges();
            return RedirectToAction("Index");

        }

        // GET: FitnessClassController/Edit/5

        [HttpGet]
        public ActionResult Edit(int id)
        {
            return View(_cc.FitnessClasses.Find(id));
        }

        // POST: FitnessClassController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int FitnessClassId, FitnessClass model)
        {
            try
            {
                _cc.Entry(model).State = EntityState.Modified;
                _cc.SaveChanges();

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }

          
        }


        [HttpPost,ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            _cc.FitnessClasses.Remove(_cc.FitnessClasses.Find(id));
            _cc.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
