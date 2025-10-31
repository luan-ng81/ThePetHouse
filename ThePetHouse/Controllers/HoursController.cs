using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ThePetHouse.Controllers
{
    public class HoursController : Controller
    {
        // GET: Hours
        public ActionResult Index()
        {
            ViewBag.Message = "Hours page.";

            return View();
        }
    }
}