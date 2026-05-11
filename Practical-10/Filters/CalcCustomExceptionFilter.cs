using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Practical_10.Filters
{
    public class CalcCustomExceptionFilter : FilterAttribute, IExceptionFilter
    {
        public void OnException(ExceptionContext filtercontext)
        {
            filtercontext.ExceptionHandled = true;

            string msg = filtercontext.Exception.Message;
            filtercontext.Result = new ViewResult
            {
                ViewName = "CalcError",
                ViewData = new ViewDataDictionary<string>(msg)
            };

        }
    }
}