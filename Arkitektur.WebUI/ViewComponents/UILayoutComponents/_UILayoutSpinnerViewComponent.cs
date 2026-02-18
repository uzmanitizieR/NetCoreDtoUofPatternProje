using Microsoft.AspNetCore.Mvc;

namespace Arkitektur.WebUI.ViewComponents.UILayoutComponents;

public class _UILayoutSpinnerViewComponent: ViewComponent
{
    public IViewComponentResult Invoke()
    {
        return View();
    }
}