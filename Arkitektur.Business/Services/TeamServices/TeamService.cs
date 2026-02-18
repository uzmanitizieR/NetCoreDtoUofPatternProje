using Arkitektur.Business.Base;
using Arkitektur.Business.DTOs.TeamDtos;
using Arkitektur.DataAccess.Repositories;
using Arkitektur.DataAccess.UOW;
using Arkitektur.Entity.Entities;
using FluentValidation;
using Mapster;
using Microsoft.EntityFrameworkCore;

namespace Arkitektur.Business.Services.TeamServices;

public class TeamService(IGenericRepository<Team> _repository, IUnitOfWork _unitOfWork, IValidator<Team> _validator): ITeamService
{
    public async Task<BaseResult<object>> CreateAsync(CreateTeamDto TeamDto)
    {
        var Team = TeamDto.Adapt<Team>();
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
            return BaseResult<object>.Fail("Team Not Found");
        }

        _repository.Delete(Team);
        var result = await _unitOfWork.SaveChangesAsync();
        return result ? BaseResult<object>.Success() : BaseResult<object>.Fail("Delete Failed");


    }

    public async Task<BaseResult<List<ResultTeamDto>>> GetAllAsync()
    {
        var categories = await _repository.GetAllAsync();
        var mappedResult = categories.Adapt<List<ResultTeamDto>>();
        return BaseResult<List<ResultTeamDto>>.Success(mappedResult);
    }

    public async Task<BaseResult<List<ResultTeamDto>>> GetTeamsWithSocialsAsync()
    {
        var query = _repository.GetQueryable();

        var values = await query.Include(t => t.TeamSocials).ToListAsync();
        var mappedValues = values.Adapt<List<ResultTeamDto>>();
        return BaseResult<List<ResultTeamDto>>.Success(mappedValues);
    }

    public async Task<BaseResult<ResultTeamDto>> GetByIdAsync(int id)
    {
        var Team = await _repository.GetByIdAsync(id);
        if (Team is null)
        {
            return BaseResult<ResultTeamDto>.Fail("Team Not Found");
        }

        var mappedResult = Team.Adapt<ResultTeamDto>();
        return BaseResult<ResultTeamDto>.Success(mappedResult);
    }

        
    public async Task<BaseResult<object>> UpdateAsync(UpdateTeamDto TeamDto)
    {
        var Team = TeamDto.Adapt<Team>();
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