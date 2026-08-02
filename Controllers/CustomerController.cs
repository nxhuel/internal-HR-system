using Microsoft.AspNetCore.Mvc;

namespace CustomersApi.Controllers
{
    public class CustomerController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
