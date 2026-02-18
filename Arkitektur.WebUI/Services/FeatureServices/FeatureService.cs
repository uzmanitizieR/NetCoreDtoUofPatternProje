using Arkitektur.WebUI.Base;
using Arkitektur.WebUI.DTOs.FeatureDtos;
using Arkitektur.WebUI.Exceptions;
using Arkitektur.WebUI.Services.FileServices;

namespace Arkitektur.WebUI.Services.FeatureServices;

public class FeatureService(HttpClient _client,IFileService _fileService): IFeatureService
{
    public async Task<BaseResult<List<ResultFeatureDto>>> GetAllAsync()
    {
        return await _client.GetFromJsonAsync<BaseResult<List<ResultFeatureDto>>>("Features");
    }

    public async Task<BaseResult<UpdateFeatureDto>> GetByIdAsync(int id)
    {
        return await _client.GetFromJsonAsync<BaseResult<UpdateFeatureDto>>("Features/" + id);
    }

    public async Task<BaseResult<object>> CreateAsync(CreateFeatureDto FeatureDto)
    {
        var imageResponse = await _fileService.UploadFileAsync(FeatureDto.File);
        if (imageResponse.IsFailure)
        {
            throw new ApiValidationException(imageResponse.Errors);
        }
        FeatureDto.BackgroundImage = imageResponse.Data.ImageUrl;
        var response = await _client.PostAsJsonAsync("Features", FeatureDto);
        var result = await response.Content.ReadFromJsonAsync<BaseResult<object>>();
        return result.IsFailure ? throw new ApiValidationException(result.Errors) : result;
    }

    public async Task<BaseResult<object>> UpdateAsync(UpdateFeatureDto FeatureDto)
    {
        if (FeatureDto.File is not null)
        {
            await _fileService.DeleteFileAsync(FeatureDto.BackgroundImage);
            var imageResponse = await _fileService.UploadFileAsync(FeatureDto.File);
            FeatureDto.BackgroundImage = imageResponse.Data.ImageUrl;
        }
        var response = await _client.PutAsJsonAsync("Features", FeatureDto);
        var result = await response.Content.ReadFromJsonAsync<BaseResult<object>>();
        return result.IsFailure ? throw new ApiValidationException(result.Errors) : result;
    }

    public async Task<BaseResult<object>> DeleteAsync(int id)
    {
        var Feature = await _client.GetFromJsonAsync<BaseResult<ResultFeatureDto>>("Features/" + id);
        await _fileService.DeleteFileAsync(Feature.Data.BackgroundImage);
        var response = await _client.DeleteAsync("Features/" + id);
        return await response.Content.ReadFromJsonAsync<BaseResult<object>>();
    }

    public async Task<BaseResult<List<ResultFeatureDto>>> GetFeaturesWithCategoriesAsync()
    {
        return await _client.GetFromJsonAsync<BaseResult<List<ResultFeatureDto>>>("Features/WithCategories");
    }
}