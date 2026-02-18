using Microsoft.AspNetCore.Mvc;

namespace Arkitektur.WebUI.ViewComponents.UILayoutComponents;

public class _UILayoutNavbarViewComponent: ViewComponent
{
    public IViewComponentResult Invoke()
    {
        return View();
    }
}