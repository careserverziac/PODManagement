using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace PODManagement.Controllers
{
    public class HomeController : Controller
    {
      

        public ActionResult Contact()
        {

            return View();
        }
        public ActionResult PODManagement()
        {
            return View();
        }
        public ActionResult Features()
        {
            return View();
        }

    }
}