using Microsoft.AspNetCore.Mvc;

namespace Presentation_Layer.Controllers
{
    public class PatientController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
