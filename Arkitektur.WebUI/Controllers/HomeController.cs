using Microsoft.AspNetCore.Mvc;

namespace Arkitektur.WebUI.Controllers;

public class HomeController : Controller
{

    public IActionResult Index()
    {
        return View();
    }



}