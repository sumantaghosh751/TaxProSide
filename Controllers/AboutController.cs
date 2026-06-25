using Microsoft.AspNetCore.Mvc;

namespace TaxProSide.Controllers
{
    public class AboutController : Controller
    {
        public IActionResult Index() => View();
    }
}
