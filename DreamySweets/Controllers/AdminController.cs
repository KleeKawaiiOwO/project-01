using DreamySweets.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace DreamySweets.Controllers
{
    public class AdminController : Controller
    {
        private DreamySweetsDBEntities db = new DreamySweetsDBEntities();

        // GET: Admin
        public ActionResult Index()
        {
            return View(db.Products.ToList());
        }
    }
}