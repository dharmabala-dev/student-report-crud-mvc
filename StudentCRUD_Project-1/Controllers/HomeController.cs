using StudentCRUD_Project_1.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace StudentCRUD_Project_1.Controllers
{
    public class BaseController : Controller
    {
        protected override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            // Check if the session has expired
            if (Session["User_Id"] == null)
            {
                // Redirect to the login or timeout page
                filterContext.Result = RedirectToAction("Index", "Home");
            }

            base.OnActionExecuting(filterContext);
        }
    }
    public class HomeController : Controller
    {

        private readonly Student_DatabaseEntities2 db = new Student_DatabaseEntities2();
        public ActionResult Index()
        {
            //ModelState.Clear();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(User objcheck)
        {
            if (ModelState.IsValid)
            {
                    var obj = db.Users.Where(user => user.Username.Equals(objcheck.Username) && user.Password.Equals(objcheck.Password)).FirstOrDefault();
                    if (obj != null)
                    {
                        Session["User_Id"] = obj.User_Id.ToString();
                        Session["Firstname"] = obj.Firstname.ToString();
                        return RedirectToAction("Index", "Student_Detail");
                    }
                    else
                    {
                        ModelState.AddModelError("", "Incorrect Username and Password");
                    }
            }

            
            return View(objcheck);
        }

        public ActionResult Logout() 
        {
            Session.Clear();
            return RedirectToAction("Index", "Home");
        }
        //public ActionResult About()
        //{
        //    ViewBag.Message = "Your application description page.";

        //    return View();
        //}

        //public ActionResult Contact()
        //{
        //    ViewBag.Message = "Your contact page.";

        //    return View();
        //}
    }
}