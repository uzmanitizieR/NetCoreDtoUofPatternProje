using Arkitektur.WebUI.Consts;
using Arkitektur.WebUI.DTOs.CategoryDtos;
using Arkitektur.WebUI.Services.CategoryServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace Arkitektur.WebUI.Areas.Admin.Controllers;

[Area(Area.Admin)]
[Authorize(Roles = Roles.Admin)]
public class CategoryController(ICategoryService _categoryService) : Controller
{
    public async Task<IActionResult> Index()
    {
        var response = await _categoryService.GetAllAsync();
        return View(response.Data);
    }

    public IActionResult CreateCategory()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> CreateCategory(CreateCategoryDto categoryDto)
    {
        await _categoryService.CreateAsync(categoryDto);
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> EditCategory(int id)
    {
        var response = await _categoryService.GetByIdAsync(id);
        return View(response.Data);
    }

    [HttpPost]
    public async Task<IActionResult> EditCategory(UpdateCategoryDto categoryDto)
    {
        await _categoryService.UpdateAsync(categoryDto);
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> DeleteCategory(int id)
    {
        await _categoryService.DeleteAsync(id);
        return RedirectToAction(nameof(Index));
    }
}