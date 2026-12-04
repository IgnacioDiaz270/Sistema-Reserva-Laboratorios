using Microsoft.AspNetCore.Mvc;

namespace Prueba3_ReservaLaboratorios_Base.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        return RedirectToAction("Index", "Reservas");
    }

    public IActionResult Error()
    {
        return View();
    }
}
