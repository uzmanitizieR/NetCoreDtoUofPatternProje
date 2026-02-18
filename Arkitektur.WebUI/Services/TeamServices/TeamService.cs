using Arkitektur.WebUI.Base;
using Arkitektur.WebUI.DTOs.TeamDtos;
using Arkitektur.WebUI.Exceptions;
using Arkitektur.WebUI.Services.FileServices;

namespace Arkitektur.WebUI.Services.TeamServices;

public class TeamService(HttpClient _client,IFileService _fileService): ITeamService
{
    public async Task<BaseResult<List<ResultTeamDto>>> GetAllAsync()
    {
        return await _client.GetFromJsonAsync<BaseResult<List<ResultTeamDto>>>("Teams");
    }

    public async Task<BaseResult<UpdateTeamDto>> GetByIdAsync(int id)
    {
        return await _client.GetFromJsonAsync<BaseResult<UpdateTeamDto>>("Teams/" + id);
    }

    public async Task<BaseResult<object>> CreateAsync(CreateTeamDto TeamDto)
    {
        var imageResponse = await _fileService.UploadFileAsync(TeamDto.File);
        if (imageResponse.IsFailure)
        {
            throw new ApiValidationException(imageResponse.Errors);
        }
        TeamDto.ImageUrl = imageResponse.Data.ImageUrl;
        var response = await _client.PostAsJsonAsync("Teams", TeamDto);
        var result = await response.Content.ReadFromJsonAsync<BaseResult<object>>();
        return result.IsFailure ? throw new ApiValidationException(result.Errors) : result;
    }

    public async Task<BaseResult<object>> UpdateAsync(UpdateTeamDto TeamDto)
    {
        if (TeamDto.File is not null)
        {
            await _fileService.DeleteFileAsync(TeamDto.ImageUrl);
            var imageResponse = await _fileService.UploadFileAsync(TeamDto.File);
            TeamDto.ImageUrl = imageResponse.Data.ImageUrl;
        }
        var response = await _client.PutAsJsonAsync("Teams", TeamDto);
        var result = await response.Content.ReadFromJsonAsync<BaseResult<object>>();
        return result.IsFailure ? throw new ApiValidationException(result.Errors) : result;
    }

    public async Task<BaseResult<object>> DeleteAsync(int id)
    {
        var Team = await _client.GetFromJsonAsync<BaseResult<ResultTeamDto>>("Teams/" + id);
        await _fileService.DeleteFileAsync(Team.Data.ImageUrl);
        var response = await _client.DeleteAsync("Teams/" + id);
        return await response.Content.ReadFromJsonAsync<BaseResult<object>>();
    }

    public async Task<BaseResult<List<ResultTeamDto>>> GetTeamsWithSocialsAsync()
    {
        return await _client.GetFromJsonAsync<BaseResult<List<ResultTeamDto>>>("Teams/WithSocials");
    }
}