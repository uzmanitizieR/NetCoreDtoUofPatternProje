using Arkitektur.WebUI.Consts;
using Arkitektur.WebUI.DTOs.TeamDtos;
using Arkitektur.WebUI.Services.TeamServices;
using Arkitektur.WebUI.Services.TeamSocialServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Arkitektur.WebUI.Areas.Admin.Controllers;

[Area(Area.Admin)]
[Authorize(Roles = Roles.Admin)]

public class TeamController(ITeamService _teamService) : Controller
{
    public async Task<ActionResult> Index()
    {
        var result = await _teamService.GetAllAsync();
        return View(result.Data);
    }
    public IActionResult CreateTeam()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> CreateTeam(CreateTeamDto TeamDto)
    {
        await _teamService.CreateAsync(TeamDto);
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> UpdateTeam(int id)
    {
        var response = await _teamService.GetByIdAsync(id);
        return View(response.Data);
    }

    [HttpPost]
    public async Task<IActionResult> UpdateTeam(UpdateTeamDto TeamDto)
    {
        await _teamService.UpdateAsync(TeamDto);
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> DeleteTeam(int id)
    {
        await _teamService.DeleteAsync(id);
        return RedirectToAction(nameof(Index));
    }

       
}