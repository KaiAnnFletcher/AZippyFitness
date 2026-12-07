using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AZippyFitness.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.CodeAnalysis;
using Microsoft.EntityFrameworkCore;

namespace SD733Week4.Models
    //Created by:Khamisha Wilson
{
    public class ClassSessionController : Controller
    {
        private readonly MemberDbContext _context;

        public ClassSessionController(MemberDbContext context)
        {
            _context = context;
        }

        // GET: ClassSession
        public async Task<IActionResult> Index()
        {
            var memberDbContext = _context.ClassSessions.Include(c => c.FitnessClass).Include(c => c.Location);
            return View(await memberDbContext.ToListAsync());
        }

        // GET: ClassSession/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || _context.ClassSessions == null)
            {
                return NotFound();
            }

            var classSession = await _context.ClassSessions
                .Include(c => c.FitnessClass)
                .Include(c => c.Location)
                .FirstOrDefaultAsync(m => m.ClassSessionId == id);
            if (classSession == null)
            {
                return NotFound();
            }

            return View(classSession);
        }

        // GET: ClassSession/Create
        public IActionResult Create()
        {
            var FitnessClassTitle = (from f in _context.FitnessClasses
                                     select new
                                     {
                                         f.FitnessClassId,
                                         f.FitnessClassTitle
                                     }).ToList();
            var Locations = (from l in _context.MemberLocations
                             select new
                             {
                                 l.LocationId,
                                 l.LocationCity
                             }).ToList();
            ViewBag.FitnessClassTitle = FitnessClassTitle;
            ViewBag.Locations = Locations;
             return View();
        }

        // POST: ClassSession/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ClassSessionId,FitnessClassId,ClassSessionStartTime,LocationId")] ClassSession classSession)
        {
            if (ModelState.IsValid)
            {
                _context.Add(classSession);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["FitnessClassId"] = new SelectList(_context.FitnessClasses, "FitnessClassId", "FitnessClassId", classSession.FitnessClassId);
            ViewData["LocationId"] = new SelectList(_context.MemberLocations, "LocationId", "LocationId", classSession.LocationId);
            return View(classSession);
        }

        // GET: ClassSession/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null || _context.ClassSessions == null)
            {
                return NotFound();
            }

            var classSession = await _context.ClassSessions.FindAsync(id);
            if (classSession == null)
            {
                return NotFound();
            }
            else
            {
                /*var FitnessClassTitle = (from f in _context.FitnessClasses
                                         select new
                                         {
                                             f.FitnessClassId,
                                             f.FitnessClassTitle
                                         }).Where(x => x.FitnessClassId == classSession.FitnessClassId).ToList();
                var Locations = (from l in _context.MemberLocations
                                 select new
                                 {
                                     l.LocationId,
                                     l.LocationCity
                                 }).Where(x => x.LocationId == classSession.LocationId).ToList();
                ViewBag.FitnessClassTitle = FitnessClassTitle;
                ViewBag.Locations = Locations;*/

                var fitnessClassTitle = (from f in _context.FitnessClasses
                                         select new
                                         {
                                             f.FitnessClassId,
                                             f.FitnessClassTitle
                                         }).ToList();
                var locations = (from l in _context.MemberLocations
                                 select new
                                 {
                                     l.LocationId,
                                     l.LocationCity
                                 }).ToList();
                ViewBag.fitnessClassTitle = fitnessClassTitle;
                ViewBag.locations = locations;
                return View(classSession);
            }
        }

        // POST: ClassSession/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ClassSessionId,FitnessClassId,ClassSessionStartTime,LocationId")] ClassSession classSession)
        {
            if (id != classSession.ClassSessionId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(classSession);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ClassSessionExists(classSession.ClassSessionId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["FitnessClassId"] = new SelectList(_context.FitnessClasses, "FitnessClassId", "FitnessClassId", classSession.FitnessClassId);
            ViewData["LocationId"] = new SelectList(_context.MemberLocations, "LocationId", "LocationId", classSession.LocationId);
            return View(classSession);
        }

        // GET: ClassSession/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || _context.ClassSessions == null)
            {
                return NotFound();
            }

            var classSession = await _context.ClassSessions
                .Include(c => c.FitnessClass)
                .Include(c => c.Location)
                .FirstOrDefaultAsync(m => m.ClassSessionId == id);
            if (classSession == null)
            {
                return NotFound();
            }

            return View(classSession);
        }

        // POST: ClassSession/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (_context.ClassSessions == null)
            {
                return Problem("Entity set 'MemberDbContext.ClassSessions'  is null.");
            }
            var classSession = await _context.ClassSessions.FindAsync(id);
            if (classSession != null)
            {
                _context.ClassSessions.Remove(classSession);
            }
            
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        private bool ClassSessionExists(int id)
        {
          return (_context.ClassSessions?.Any(e => e.ClassSessionId == id)).GetValueOrDefault();
        }
    }
}
