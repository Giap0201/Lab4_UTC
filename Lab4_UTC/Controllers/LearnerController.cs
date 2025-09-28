using Lab4_UTC.Data;
using Lab4_UTC.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Lab4_UTC.Controllers
{
    public class LearnerController : Controller
    {
        private SchoolContext db;

        public LearnerController(SchoolContext context)
        {
            db = context;
        }

        public IActionResult Index()
        {
            var learners = db.Learners.Include(m => m.Major).ToList();
            return View(learners);
        }

        public IActionResult Create()
        {
            //Dung 1 trong 2 cach  de tao selectList gui ve view qua viewBag
            //hien thi danh sach cac Major
            //cach 1:
            var majors = new List<SelectListItem>();
            foreach (var major in db.Majors)
            {
                majors.Add(new SelectListItem
                {
                    Text = major.MajorName,
                    Value = major.MajorId.ToString()
                });
            }
            ViewBag.MajorId = majors;
            ViewBag.MajorId = new SelectList(db.Majors, "MajorId", "MajorName"); //cach 2
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create([Bind("FirstMidName,LastName,MajorId,EnrollmentDate")] Learner learner)
        {
            if (ModelState.IsValid)
            {
                db.Learners.Add(learner);
                db.SaveChanges();
                return RedirectToAction(nameof(Index));
            }

            //Dung 1 trong 2 cach  de tao selectList gui ve view qua viewBag hien thi danh sach cac Major
            ViewBag.MajorId = new SelectList(db.Majors, "MajorId", "MajorName"); //cach 2

            return View(learner);
        }

        public IActionResult Edit(int Id)
        {
            if (Id == null || db.Learners == null)
            {
                return NotFound();
            }
            var learner = db.Learners.Find(Id);
            if (learner == null)
            {
                return NotFound();
            }
            ViewBag.MajorId = new SelectList(db.Majors, "MajorId", "MajorName", learner.MajorId); //cach 2
            return View(learner);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int Id, [Bind("LearnerId,FirstMidName,LastName,MajorId,EnrollmentDate")] Learner learner)
        {
            if (Id != learner.LearnerId)
            {
                return NotFound();
            }
            if (ModelState.IsValid)
            {
                try
                {
                    db.Update(learner);
                    db.SaveChanges();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!LearnerExists(learner.LearnerId))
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
            ViewBag.MajorId = new SelectList(db.Majors, "MajorId", "MajorName", learner.MajorId); //cach 2
            return View(learner);
        }

        private bool LearnerExists(int id)
        {
            return (db.Learners?.Any(e => e.LearnerId == id)).GetValueOrDefault();
        }

        public IActionResult Delete(int Id)
        {
            if (Id == null || db.Learners == null)
            {
                return NotFound();
            }
            var learner = db.Learners
                .Include(m => m.Major)
                .Include(l => l.Enrollments)
                .FirstOrDefault(m => m.LearnerId == Id);
            if (learner == null)
            {
                return NotFound();
            }
            if (learner.Enrollments.Count > 0)
            {
                return Content("This learner has some enrollments, can not delete");
            }
            return View(learner);
        }

        [HttpPost(), ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int Id)
        {
            if (db.Learners == null)
            {
                return Problem("Entity set 'SchoolContext.Learners'  is null.");
            }
            var learner = db.Learners.Find(Id);
            if (learner != null)
            {
                db.Learners.Remove(learner);
            }
            db.SaveChanges();
            return RedirectToAction(nameof(Index));
        }
    }
}