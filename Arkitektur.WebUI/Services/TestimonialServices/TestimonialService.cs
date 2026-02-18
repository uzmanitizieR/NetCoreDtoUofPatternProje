using Arkitektur.WebUI.Base;
using Arkitektur.WebUI.DTOs.TestimonialDtos;
using Arkitektur.WebUI.Exceptions;
using Arkitektur.WebUI.Services.FileServices;

namespace Arkitektur.WebUI.Services.TestimonialServices;

public class TestimonialService(HttpClient _client,IFileService _fileService): ITestimonialService
{
    public async Task<BaseResult<List<ResultTestimonialDto>>> GetAllAsync()
    {
        return await _client.GetFromJsonAsync<BaseResult<List<ResultTestimonialDto>>>("Testimonials");
    }

    public async Task<BaseResult<UpdateTestimonialDto>> GetByIdAsync(int id)
    {
        return await _client.GetFromJsonAsync<BaseResult<UpdateTestimonialDto>>("Testimonials/" + id);
    }

    public async Task<BaseResult<object>> CreateAsync(CreateTestimonialDto TestimonialDto)
    {
        var imageResponse = await _fileService.UploadFileAsync(TestimonialDto.File);
        if (imageResponse.IsFailure)
        {
            throw new ApiValidationException(imageResponse.Errors);
        }
        TestimonialDto.ImageUrl = imageResponse.Data.ImageUrl;
        var response = await _client.PostAsJsonAsync("Testimonials", TestimonialDto);
        var result = await response.Content.ReadFromJsonAsync<BaseResult<object>>();
        return result.IsFailure ? throw new ApiValidationException(result.Errors) : result;
    }

    public async Task<BaseResult<object>> UpdateAsync(UpdateTestimonialDto TestimonialDto)
    {
        if (TestimonialDto.File is not null)
        {
            await _fileService.DeleteFileAsync(TestimonialDto.ImageUrl);
            var imageResponse = await _fileService.UploadFileAsync(TestimonialDto.File);
            TestimonialDto.ImageUrl = imageResponse.Data.ImageUrl;
        }
        var response = await _client.PutAsJsonAsync("Testimonials", TestimonialDto);
        var result = await response.Content.ReadFromJsonAsync<BaseResult<object>>();
        return result.IsFailure ? throw new ApiValidationException(result.Errors) : result;
    }

    public async Task<BaseResult<object>> DeleteAsync(int id)
    {
        var Testimonial = await _client.GetFromJsonAsync<BaseResult<ResultTestimonialDto>>("Testimonials/" + id);
        await _fileService.DeleteFileAsync(Testimonial.Data.ImageUrl);
        var response = await _client.DeleteAsync("Testimonials/" + id);
        return await response.Content.ReadFromJsonAsync<BaseResult<object>>();
    }
}