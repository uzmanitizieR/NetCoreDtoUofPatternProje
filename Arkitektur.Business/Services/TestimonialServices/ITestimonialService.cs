using Arkitektur.Business.Base;
using Arkitektur.Business.DTOs.TestimonialDtos;

namespace Arkitektur.Business.Services.TestimonialServices;

public interface ITestimonialService
{
    Task<BaseResult<List<ResultTestimonialDto>>> GetAllAsync();
    Task<BaseResult<ResultTestimonialDto>> GetByIdAsync(int id);
    Task<BaseResult<object>> CreateAsync(CreateTestimonialDto testimonialDto);
    Task<BaseResult<object>> DeleteAsync(int id);
    Task<BaseResult<object>> UpdateAsync(UpdateTestimonialDto testimonialDto);
}