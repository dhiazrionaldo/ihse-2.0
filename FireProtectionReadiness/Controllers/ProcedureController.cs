using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace Fire_Protection_Readiness.Controllers
{
    public class ProcedureController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}