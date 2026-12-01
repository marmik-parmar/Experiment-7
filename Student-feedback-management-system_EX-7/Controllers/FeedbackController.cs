using Student_feedback_management_system_EX_7.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Student_feedback_management_system_EX_7.Controllers
{
    public class FeedBackController : Controller
    {
        static List<Student_feedback_management_system_EX_7.Models.Feedback> feedbackList = new List<Feedback>();
        public ActionResult Index()
        {
            return View();
        }
        [HttpGet]
        public ActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Create(Feedback feedback)
        {
            feedbackList.Add(feedback);
            return RedirectToAction("List");
        }
        public ActionResult List()
        {
            return View(feedbackList);
        }
    }
}