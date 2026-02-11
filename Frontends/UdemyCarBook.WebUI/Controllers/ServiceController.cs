using Microsoft.AspNetCore.Mvc;
using UdemyCarBook.Dto.ServiceDtos;
using UdemyCarBook.Dto.TestimonialDtos;

namespace UdemyCarBook.WebUI.Controllers
{
    public class ServiceController : Controller
    {
         
        public  IActionResult Index()
        {
            ViewBag.v1 = "Hakkımızda";
            ViewBag.v2 = "Hizmetlerimiz";
            return View();

        }
    }
}
