//This code was written by Kai-Ann Fletcher

using AZippyFitness.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;

namespace AZippyFitness.Controllers
{
    public class PersonalTrainerController : Controller
    {
        private MemberDbContext _context;

        public PersonalTrainerController(MemberDbContext context)
        {
            _context = context;
        }
        
        public IActionResult Index()
        {
            return View(_context.PersonalTrainers.ToList());
        }


        public IActionResult Create()
        {
            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(PersonalTrainer personaltrainer)
        {
            if (ModelState.IsValid)
            {
                _context.PersonalTrainers.Add(personaltrainer);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(personaltrainer);
        }

        // GET: /Personal/Delete/5
        public ActionResult Delete(int? id)
        {
            PersonalTrainer personaltrainer = _context.PersonalTrainers.Find(id);
                return View(personaltrainer);
        }

        //POST: /PersonalTrainer/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            PersonalTrainer personaltrainer = _context.PersonalTrainers.Find(id);
            _context.PersonalTrainers.Remove(personaltrainer);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }


        // GET: PersonalTrainer/Edit/5
        public ActionResult Edit(int? id)
        {
            
            PersonalTrainer personaltrainer = _context.PersonalTrainers.Find(id);
            
            return View(personaltrainer);
        }

        // POST: PersonalTrainer/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        //[HttpPost, ActionName("Edit")]
        //[ValidateAntiForgeryToken]
        public async Task<IActionResult> ConfirmEdit(int id, [Bind("TrainerId, TrainerFirstName, TrainerLastName, Gender, TrainerSpecialties, TrainerPrimaryLocationId")] PersonalTrainer personaltrainer)
        { 
               try
            
                {
                   _context.Update(personaltrainer);
                await _context.SaveChangesAsync();
                    return RedirectToAction("Index");
                }
                catch (RetryLimitExceededException /* dex */)
                {
                    //Log the error (uncomment dex variable name and add a line here to write a log.
                    ModelState.AddModelError("", "Unable to save changes. Try again, and if the problem persists, see your system administrator.");
                }
            return View(personaltrainer);
        }


        [HttpPost, ActionName("Edit")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditPost(int? id)
        {
            var trainerToUpdate = await _context.PersonalTrainers.SingleOrDefaultAsync(s => s.TrainerId == id);
            if (await TryUpdateModelAsync<PersonalTrainer>(
                trainerToUpdate,
                "",
                s => s.TrainerFirstName, s => s.TrainerLastName, s => s.Gender, s => s.TrainerSpecialties, s => s.TrainerPrimaryLocationId))
            {
                try
                {
                    await _context.SaveChangesAsync();
                    return RedirectToAction("Index");
                }
                catch (DbUpdateException /* ex */)
                {
                    //Log the error (uncomment ex variable name and wrote a log
                    ModelState.AddModelError("", "Unable to save changes. " +
                        "Try again, and if the problem persists, " +
                        "see your system administartor.");
                }
            }
            return View(trainerToUpdate);
        }
    }
}