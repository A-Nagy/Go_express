using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Go_express.Models;

namespace Go_express.Controllers
{
    public class HomeController : Controller
    {

        DPROJECTSGO_EXPRESSGO_EXPRESSDBMDFContext db = new DPROJECTSGO_EXPRESSGO_EXPRESSDBMDFContext();

        public IActionResult Index()
        {
            var trips = db.Trips.ToList();
            return View(trips);
        }

        public IActionResult Login()
        {
          
            return View();
        }
        public IActionResult MemberLogin(string username,string password)
        {
            if (username == "admin" && password == "0000")
            { 
                return Redirect("/trips"); 
            }
            return RedirectToAction("Login");
        }

    }
}
