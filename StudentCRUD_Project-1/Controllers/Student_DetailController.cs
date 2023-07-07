using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Helpers;
using System.Web.Mvc;
using StudentCRUD_Project_1.Models;

namespace StudentCRUD_Project_1.Controllers
{
    public class Student_DetailController : BaseController
    {
        private Student_DatabaseEntities2 db = new Student_DatabaseEntities2();

        // GET: Student_Detail
        public ActionResult Index()
        {
            var student_Details = db.Student_Details;
            return View(student_Details.ToList());
        }

        // GET: Student_Detail/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Student_Detail student_Detail = db.Student_Details.Find(id);
            if (student_Detail == null)
            {
                return HttpNotFound();
            }
            return View(student_Detail);
        }

        // GET: Student_Detail/Create
        public ActionResult Create()
        {
            ViewBag.Student_Id = new SelectList(db.Score_Sheets, "Student_Id", "Exam");
            return View();
        }

        // POST: Student_Detail/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "Student_Id,Firstname,Lastname,Email_Id,Grade,Division")] Student_Detail student_Detail)
        {
            if (ModelState.IsValid)
            {
                var existingStudentIds = db.Student_Details.Select(s => s.Student_Id).ToList();
                student_Detail.Grade = student_Detail.Grade.ToUpper();
                student_Detail.Division = student_Detail.Division.ToUpper();
                if (existingStudentIds.Contains(student_Detail.Student_Id))
                {
                    ModelState.AddModelError("Student_Id", string.Format("Entered student Id already exists. Please enter an Id number apart from [{0}].", string.Join(",", existingStudentIds)));
                    ViewBag.Student_Id = new SelectList(db.Score_Sheets, "Student_Id", "Exam", student_Detail.Student_Id);
                    return View(student_Detail);
                }
                if (!EmailValid(student_Detail.Email_Id))
                {
                    ModelState.AddModelError("Email_Id", "Please enter a valid email address.");
                    ViewBag.Student_Id = new SelectList(db.Score_Sheets, "Student_Id", "Exam", student_Detail.Student_Id);
                    return View(student_Detail);
                }

                if (!NameValid(student_Detail.Firstname))
                {
                    ModelState.AddModelError("Firstname", "Please enter a valid name.");
                    ViewBag.Student_Id = new SelectList(db.Score_Sheets, "Student_Id", "Exam", student_Detail.Student_Id);
                    return View(student_Detail);
                }

                if (!NameValid(student_Detail.Lastname))
                {
                    ModelState.AddModelError("Lastname", "Please enter a valid name.");
                    ViewBag.Student_Id = new SelectList(db.Score_Sheets, "Student_Id", "Exam", student_Detail.Student_Id);
                    return View(student_Detail);
                }

                if (!GradeValid(student_Detail.Grade))
                {
                    ModelState.AddModelError("Grade", "Please enter a valid grade.");
                    ViewBag.Student_Id = new SelectList(db.Score_Sheets, "Student_Id", "Exam", student_Detail.Student_Id);
                    return View(student_Detail);
                }

                if (!DivisionValid(student_Detail.Division))
                {
                    ModelState.AddModelError("Division", "Please enter a valid division.");
                    ViewBag.Student_Id = new SelectList(db.Score_Sheets, "Student_Id", "Exam", student_Detail.Student_Id);
                    return View(student_Detail);
                }
                db.Student_Details.Add(student_Detail);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.Student_Id = new SelectList(db.Score_Sheets, "Student_Id", "Exam", student_Detail.Student_Id);
            return View(student_Detail);
        }

        // GET: Student_Detail/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Student_Detail student_Detail = db.Student_Details.Find(id);
            if (student_Detail == null)
            {
                return HttpNotFound();
            }
            ViewBag.Student_Id = new SelectList(db.Score_Sheets, "Student_Id", "Exam", student_Detail.Student_Id);
            return View(student_Detail);
        }

        // POST: Student_Detail/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "Student_Id,Firstname,Lastname,Email_Id,Grade,Division")] Student_Detail student_Detail)
        {
            if (ModelState.IsValid)
            {
                student_Detail.Grade = student_Detail.Grade.ToUpper().Replace(" ", "");
                student_Detail.Division = student_Detail.Division.ToUpper().Replace(" ", "");
                if (!EmailValid(student_Detail.Email_Id))
                {
                    ModelState.AddModelError("Email_Id", "Please enter a valid email address.");
                    ViewBag.Student_Id = new SelectList(db.Score_Sheets, "Student_Id", "Exam", student_Detail.Student_Id);
                    return View(student_Detail);
                }

                if (!NameValid(student_Detail.Firstname))
                {
                    ModelState.AddModelError("Firstname", "Please enter a valid name.");
                    ViewBag.Student_Id = new SelectList(db.Score_Sheets, "Student_Id", "Exam", student_Detail.Student_Id);
                    return View(student_Detail);
                }

                if (!NameValid(student_Detail.Lastname))
                {
                    ModelState.AddModelError("Lastname", "Please enter a valid name.");
                    ViewBag.Student_Id = new SelectList(db.Score_Sheets, "Student_Id", "Exam", student_Detail.Student_Id);
                    return View(student_Detail);
                }

                if (!GradeValid(student_Detail.Grade.ToUpper()))
                {
                    ModelState.AddModelError("Grade", "Please enter a valid grade.");
                    ViewBag.Student_Id = new SelectList(db.Score_Sheets, "Student_Id", "Exam", student_Detail.Student_Id);
                    return View(student_Detail);
                }

                if (!DivisionValid(student_Detail.Division.ToUpper()))
                {
                    ModelState.AddModelError("Division", "Please enter a valid division.");
                    ViewBag.Student_Id = new SelectList(db.Score_Sheets, "Student_Id", "Exam", student_Detail.Student_Id);
                    return View(student_Detail);
                }

                //student_Detail.Grade = student_Detail.Grade.ToUpper();
                //student_Detail.Division = student_Detail.Division.ToUpper();
                db.Entry(student_Detail).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.Student_Id = new SelectList(db.Score_Sheets, "Student_Id", "Exam", student_Detail.Student_Id);
            return View(student_Detail);
        }

        // GET: Student_Detail/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Student_Detail student_Detail = db.Student_Details.Find(id);
            if (student_Detail == null)
            {
                return HttpNotFound();
            }
            return View(student_Detail);
        }

        // POST: Student_Detail/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Student_Detail student_Detail = db.Student_Details.Find(id);
            db.Student_Details.Remove(student_Detail);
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

        public bool DivisionValid(string userinput)
        {
            string[] divisionset = { "A", "B", "C", "D", "E" };
            return divisionset.Contains(userinput);
        }

        public bool GradeValid(string userinput)
        {
            string[] gradeset = { "LKG", "UKG", "1", "2", "3", "4", "5", "6", "7", "8", "9", "10", "11", "12" };
            return gradeset.Contains(userinput);
        }

        public bool EmailValid(string userinput)
        {
            if (!userinput.EndsWith(".com") || !userinput.Contains("@") || userinput.Remove(userinput.Length - 4).Contains(".") || userinput.Contains("@."))
            {
                return false;
            }
            else
            {
                return true;
            }
            //return Regex.IsMatch(userinput, @"^[^\s@]+@[^\s@]+\.[^\s@]+$");
        }

        public bool NameValid(string userinput)
        {
            return Regex.IsMatch(userinput, @"^[a-zA-Z]+$");
        }
    }
}
