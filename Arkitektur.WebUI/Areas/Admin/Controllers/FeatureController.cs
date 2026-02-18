using Arkitektur.WebUI.Consts;
using Arkitektur.WebUI.DTOs.FeatureDtos;
using Arkitektur.WebUI.Services.FeatureServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Arkitektur.WebUI.Areas.Admin.Controllers;

[Area(Area.Admin)]
[Authorize(Roles = Roles.Admin)]
public class FeatureController(IFeatureService _featureService) : Controller
{
    public async Task<IActionResult> Index()
    {
        var response = await _featureService.GetAllAsync();
        return View(response.Data);
    }

    public async Task<IActionResult> CreateFeature()
    {
            
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> CreateFeature(CreateFeatureDto FeatureDto)
    {
          
        await _featureService.CreateAsync(FeatureDto);
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> UpdateFeature(int id)
    {
            
        var response = await _featureService.GetByIdAsync(id);
        return View(response.Data);
    }

    [HttpPost]
    public async Task<IActionResult> UpdateFeature(UpdateFeatureDto FeatureDto)
    {
          
        await _featureService.UpdateAsync(FeatureDto);
        return RedirectToAction(nameof(Index));
    }


    public async Task<IActionResult> DeleteFeature(int id)
    {
        await _featureService.DeleteAsync(id);
        return RedirectToAction(nameof(Index));
    }
}