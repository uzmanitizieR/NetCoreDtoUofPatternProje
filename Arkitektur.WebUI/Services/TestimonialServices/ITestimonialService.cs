using Arkitektur.WebUI.Base;
using Arkitektur.WebUI.DTOs.TestimonialDtos;

namespace Arkitektur.WebUI.Services.TestimonialServices;

public interface ITestimonialService
{
    Task<BaseResult<List<ResultTestimonialDto>>> GetAllAsync();
    Task<BaseResult<UpdateTestimonialDto>> GetByIdAsync(int id);
    Task<BaseResult<object>> CreateAsync(CreateTestimonialDto TestimonialDto);
    Task<BaseResult<object>> UpdateAsync(UpdateTestimonialDto TestimonialDto);
    Task<BaseResult<object>> DeleteAsync(int id);
}