using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ThePetHouse.Controllers
{
    public class AdminController : Controller
    {
        // GET: Admin
        public ActionResult Index()
        {
            ViewBag.Message = "Admin page.";

            return View();
        }

        public ActionResult Pets()
        {
            ViewBag.Message = "Admin/Pets page.";

            return View();
        }

        public ActionResult Bookings()
        {
            ViewBag.Message = "Admin/Bookings page.";
            
            return View();
        }

    }
}