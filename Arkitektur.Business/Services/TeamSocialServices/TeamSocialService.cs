using Arkitektur.Business.Base;
using Arkitektur.Business.DTOs.TeamSocialDtos;
using Arkitektur.DataAccess.Repositories;
using Arkitektur.DataAccess.UOW;
using Arkitektur.Entity.Entities;
using FluentValidation;
using Mapster;
using Microsoft.EntityFrameworkCore;

namespace Arkitektur.Business.Services.TeamSocialServices;

public class TeamSocialService(
    IGenericRepository<TeamSocial> _repository,
    IUnitOfWork _unitOfWork, 
    IValidator<TeamSocial> _validator): ITeamSocialService
{
    public async Task<BaseResult<object>> CreateAsync(CreateTeamSocialDto TeamDto)
    {
        var Team = TeamDto.Adapt<TeamSocial>();
        var validationResult = await _validator.ValidateAsync(Team);
        if (!validationResult.IsValid)
        {
            return BaseResult<object>.Fail(validationResult.Errors);
        }

        await _repository.CreateAsync(Team);
        var result = await _unitOfWork.SaveChangesAsync();
        return result ? BaseResult<object>.Success(Team) : BaseResult<object>.Fail("Create Failed");
    }

    public async Task<BaseResult<object>> DeleteAsync(int id)
    {
        var Team = await _repository.GetByIdAsync(id);
        if (Team is null)
        {
            return BaseResult<object>.Fail("Team Social Not Found");
        }

        _repository.Delete(Team);
        var result = await _unitOfWork.SaveChangesAsync();
        return result ? BaseResult<object>.Success() : BaseResult<object>.Fail("Delete Failed");


    }

    public async Task<BaseResult<List<ResultTeamSocialDto>>> GetAllAsync()
    {
        var categories = await _repository.GetAllAsync();
        var mappedResult = categories.Adapt<List<ResultTeamSocialDto>>();
        return BaseResult<List<ResultTeamSocialDto>>.Success(mappedResult);
    }

    public async Task<BaseResult<List<TeamSocialWithTeamNameSurnameDto>>> GetTeamSocialWithNameSurnameAsync()
    {
        var query = _repository.GetQueryable();
        var teamSocialsWithTeam = await query.Include(x => x.Team).ToListAsync();
        var mappedValues = teamSocialsWithTeam.Adapt<List<TeamSocialWithTeamNameSurnameDto>>();
        return BaseResult<List<TeamSocialWithTeamNameSurnameDto>>.Success(mappedValues);

    }


    public async Task<BaseResult<ResultTeamSocialDto>> GetByIdAsync(int id)
    {
        var Team = await _repository.GetByIdAsync(id);
        if (Team is null)
        {
            return BaseResult<ResultTeamSocialDto>.Fail("Team Social Not Found");
        }

        var mappedResult = Team.Adapt<ResultTeamSocialDto>();
        return BaseResult<ResultTeamSocialDto>.Success(mappedResult);
    }


    public async Task<BaseResult<object>> UpdateAsync(UpdateTeamSocialDto TeamDto)
    {
        var Team = TeamDto.Adapt<TeamSocial>();
        var validationResult = await _validator.ValidateAsync(Team);
        if (!validationResult.IsValid)
        {
            return BaseResult<object>.Fail(validationResult.Errors);
        }
        _repository.Update(Team);
        var result = await _unitOfWork.SaveChangesAsync();
        return result ? BaseResult<object>.Success() : BaseResult<object>.Fail("Update Failed");
    }
}