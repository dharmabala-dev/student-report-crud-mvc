using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Mvc;
using StudentCRUD_Project_1.Models;

namespace StudentCRUD_Project_1.Controllers
{
    
    public class Score_SheetController : BaseController
    {
        private Student_DatabaseEntities2 db = new Student_DatabaseEntities2();

        // GET: Score_Sheet
        public ActionResult Index()
        {
            var score_Sheets = db.Score_Sheets;
            return View(score_Sheets.ToList());
        }

        // GET: Score_Sheet/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Score_Sheet score_Sheet = db.Score_Sheets.Find(id);
            if (score_Sheet == null)
            {
                return HttpNotFound();
            }
            return View(score_Sheet);
        }

        // GET: Score_Sheet/Create
        public ActionResult Create()
        {
            ViewBag.Student_Id = new SelectList(db.Student_Details, "Student_Id", "Student_Id");
            return View();
        }

        // POST: Score_Sheet/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "Student_Id,Exam,English,Maths,Science")] Score_Sheet score_Sheet)
        {
            if (ModelState.IsValid)
            {
                var existingStudentIds = db.Student_Details.Select(s => s.Student_Id).ToList();
                var existingssStudentIds = db.Score_Sheets.Select(s => s.Student_Id).ToList();
                //if(score_Sheet.Exam==null)
                //{
                //score_Sheet.Exam = "MA_March(2023)";
                //}
                if (!existingStudentIds.Contains(score_Sheet.Student_Id))
                { 
                    ModelState.AddModelError("Student_Id", string.Format("Entered student ID doesn't exist. Please enter an ID number from [{0}].", string.Join(",", existingStudentIds)));
                    ViewBag.Student_Id = new SelectList(db.Student_Details, "Student_Id", "Firstname", score_Sheet.Student_Id);
                    return View(score_Sheet);
                }
                if (existingssStudentIds.Contains(score_Sheet.Student_Id))
                {
                    ModelState.AddModelError("Student_Id", string.Format("Entered student ID scores have already been registered. Please enter an ID number apart from [{0}].", string.Join(",", existingssStudentIds)));
                    ViewBag.Student_Id = new SelectList(db.Student_Details, "Student_Id", "Student_Id", score_Sheet.Student_Id);
                    return View(score_Sheet);
                }
                    //if(!ExamValid(score_Sheet.Exam))
                    //{
                    //    ModelState.AddModelError("Exam", "Please enter a valid exam name.");
                    //    ViewBag.Student_Id = new SelectList(db.Student_Details, "Student_ID", "Firstname", score_Sheet.Student_Id);
                    //    return View(score_Sheet);
                    //}
                    if (!ScoreValid(score_Sheet.English))
                {
                    ModelState.AddModelError("English", "Please enter a valid score.");
                    ViewBag.Student_Id = new SelectList(db.Student_Details, "Student_Id", "Student_Id", score_Sheet.Student_Id);
                    return View(score_Sheet);
                }
                if (!ScoreValid(score_Sheet.Maths))
                {
                    ModelState.AddModelError("Maths", "Please enter a valid score.");
                    ViewBag.Student_Id = new SelectList(db.Student_Details, "Student_ID", "Student_ID", score_Sheet.Student_Id);
                    return View(score_Sheet);
                }
                if (!ScoreValid(score_Sheet.Science))
                {
                    ModelState.AddModelError("Science", "Please enter a valid score.");
                    ViewBag.Student_Id = new SelectList(db.Student_Details, "Student_Id", "Student_Id", score_Sheet.Student_Id);
                    return View(score_Sheet);
                }
                db.Score_Sheets.Add(score_Sheet);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.Student_Id = new SelectList(db.Student_Details, "Student_Id", "Student_Id", score_Sheet.Student_Id);
            return View(score_Sheet);
        }

        // GET: Score_Sheet/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Score_Sheet score_Sheet = db.Score_Sheets.Find(id);
            if (score_Sheet == null)
            {
                return HttpNotFound();
            }
            ViewBag.Student_Id = new SelectList(db.Student_Details, "Student_Id", "Student_Id", score_Sheet.Student_Id);
            return View(score_Sheet);
        }

        // POST: Score_Sheet/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "Student_Id,Exam,English,Maths,Science")] Score_Sheet score_Sheet)
        {
            if (ModelState.IsValid)
            {
                //if (score_Sheet.Exam == "")
                //{
                //    score_Sheet.Exam = "MA_March(2023)";
                //}
                //if (!ExamValid(score_Sheet.Exam))
                //{
                //    ModelState.AddModelError("Exam", "Please enter a valid exam name.");
                //    ViewBag.Student_Id = new SelectList(db.Student_Details, "Student_ID", "Firstname", score_Sheet.Student_Id);
                //    return View(score_Sheet);
                //}
                if (!ScoreValid(score_Sheet.English))
                {
                    ModelState.AddModelError("English", "Please enter a valid score.");
                    ViewBag.Student_Id = new SelectList(db.Student_Details, "Student_Id", "Student_Id", score_Sheet.Student_Id);
                    return View(score_Sheet);
                }
                if (!ScoreValid(score_Sheet.Maths))
                {
                    ModelState.AddModelError("Maths", "Please enter a valid score.");
                    ViewBag.Student_Id = new SelectList(db.Student_Details, "Student_Id", "Student_Id", score_Sheet.Student_Id);
                    return View(score_Sheet);
                }
                if (!ScoreValid(score_Sheet.Science))
                {
                    ModelState.AddModelError("Science", "Please enter a valid score.");
                    ViewBag.Student_Id = new SelectList(db.Student_Details, "Student_Id", "Student_Id", score_Sheet.Student_Id);
                    return View(score_Sheet);
                }
                db.Entry(score_Sheet).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.Student_Id = new SelectList(db.Student_Details, "Student_Id", "Student_Id", score_Sheet.Student_Id);
            return View(score_Sheet);
        }

        // GET: Score_Sheet/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Score_Sheet score_Sheet = db.Score_Sheets.Find(id);
            if (score_Sheet == null)
            {
                return HttpNotFound();
            }
            return View(score_Sheet);
        }

        // POST: Score_Sheet/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Score_Sheet score_Sheet = db.Score_Sheets.Find(id);
            db.Score_Sheets.Remove(score_Sheet);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }

        public bool ScoreValid(int? score)
        {
            if ((score<0||score>100)&&score!=null)
            {
                return false;
            }
            else
            {
                return true;
            }
            //return Regex.IsMatch(userinput, @"^[^\s@]+@[^\s@]+\.[^\s@]+$");
        }

        private bool ExamValid(string userinput)
        {
            return Regex.IsMatch(userinput, @"^.._.*\(20[0-9][0-9]\)$");
        }
    }


}
