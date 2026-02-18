using Arkitektur.Business.DTOs.FeatureDtos;
using Arkitektur.Business.Services.FeatureServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Arkitektur.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class FeaturesController(IFeatureService featureService) : ControllerBase
{
    [AllowAnonymous]
    [HttpGet]
    public async Task<ActionResult<List<ResultFeatureDto>>> GetAll()
    {
        var response = await featureService.GetAllAsync();

        return response.IsSuccessful ? Ok(response) : BadRequest(response);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ResultFeatureDto>> GetById(int id)
    {
        var response = await featureService.GetByIdAsync(id);
        return response.IsSuccessful ? Ok(response) : BadRequest(response);
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateFeatureDto FeatureDto)
    {
        var response = await featureService.CreateAsync(FeatureDto);
        return response.IsSuccessful ? Ok(response) : BadRequest(response);
    }

    [HttpPut]
    public async Task<IActionResult> Update(UpdateFeatureDto FeatureDto)
    {
        var response = await featureService.UpdateAsync(FeatureDto);
        return response.IsSuccessful ? Ok(response) : BadRequest(response);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var response = await featureService.DeleteAsync(id);
        return response.IsSuccessful ? Ok(response) : BadRequest(response);
    }
}