using Practical_10.Filters;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Practical_10.Controllers
{
    public class HomeController : Controller
    {
        public ContentResult Task_2_A()
        {
            return Content("Returning Content from Task_2_A");
        }

        public FileContentResult Task_2_B()
        {
            string text = "The text to be shown in the file";

            byte[] filebyte = System.Text.Encoding.UTF8.GetBytes(text);
            var NewFile = File(filebyte, "text/plain");
            NewFile.FileDownloadName = "NewFile.txt";
            return NewFile;
           
        }

        public ActionResult Task_2_C()
        {
            Debug.WriteLine("Empty result ");
            return new EmptyResult();
        }

        public ContentResult Task_2_D()
        {
            string jscode = "<script>alert('Js Code script returning using alert')</script>";
            return Content(jscode,"text/html");
        }

        public ActionResult Task_2_E()
        {
            var student = new
            {
                Id =101,
                Name="Bhautik",
                Course = "dotnet",
                Role = "Trainee"
            };
            return Json(student, JsonRequestBehavior.AllowGet);
        }

        [OutputCache(Duration =300)]
        public ActionResult Task_3()
        {
            var dt = DateTime.Now.ToString();
            ViewBag.Date = dt;
            return View();
        }


        [HttpGet]
        public ActionResult Task_4()
        {
            return View();
        }

        [HttpPost]
        //[CalcCustomExceptionFilter]
        [HandleError(ExceptionType = typeof(DivideByZeroException),View ="DividebyZeroError")]
        public ActionResult Task_4(int num1,int num2,string op)
        {
            if(op == "div" && num2 == 0)
            {
                throw new DivideByZeroException("Cant divide by 0");
            }
            if(num1 < 0 || num2 < 0)
            {
                throw new Exception("Enter Positive numbers");
            }
            int result = 0;
            if(op == "add")
            {
                result = num1 + num2;
            }
            if(op == "div")
            {
                result = num1 / num2;
            }

            ViewBag.Result = result;
            return View("Task_4");
        }

    }
}