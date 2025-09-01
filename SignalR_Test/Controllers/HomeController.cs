using Microsoft.AspNetCore.Mvc;

namespace CounterServer.Controllers;

public class HomeController : Controller
{
    public IActionResult Index() => View();
}
