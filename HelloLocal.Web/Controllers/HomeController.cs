using HelloLocal.Web.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace HelloLocal.Web.Controllers
{
    public class HomeController : Controller
    {
        [Route("Home/StatusCodeError/{statusCode}")]
        public IActionResult StatusCodeError(int statusCode)
        {
            if (statusCode == 404)
            {
                return View("NotFound");
            }

            return View("ServerError");
        }

        [Route("Home/ServerError")]
        public IActionResult ServerError()
        {
            return View("ServerError");
        }
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
