using Arkitektur.Business.Base;
using Arkitektur.Business.DTOs.TeamSocialDtos;

namespace Arkitektur.Business.Services.TeamSocialServices;

public interface ITeamSocialService
{
    Task<BaseResult<List<ResultTeamSocialDto>>> GetAllAsync();
    Task<BaseResult<List<TeamSocialWithTeamNameSurnameDto>>> GetTeamSocialWithNameSurnameAsync();
    Task<BaseResult<ResultTeamSocialDto>> GetByIdAsync(int id);
    Task<BaseResult<object>> CreateAsync(CreateTeamSocialDto TeamSocialDto);
    Task<BaseResult<object>> DeleteAsync(int id);
    Task<BaseResult<object>> UpdateAsync(UpdateTeamSocialDto TeamSocialDto);
}