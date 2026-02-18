using Microsoft.AspNetCore.Mvc;

namespace Arkitektur.WebUI.ViewComponents.UILayoutComponents;

public class _UILayoutFooterViewComponent: ViewComponent
{
    public IViewComponentResult Invoke()
    {
        return View();
    }
}