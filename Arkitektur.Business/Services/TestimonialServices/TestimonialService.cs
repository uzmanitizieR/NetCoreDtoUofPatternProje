using Arkitektur.Business.Base;
using Arkitektur.Business.DTOs.TestimonialDtos;
using Arkitektur.DataAccess.Repositories;
using Arkitektur.DataAccess.UOW;
using Arkitektur.Entity.Entities;
using FluentValidation;
using Mapster;

namespace Arkitektur.Business.Services.TestimonialServices;

public class TestimonialService(IGenericRepository<Testimonial> TestimonialRepository, IUnitOfWork unitOfWork, IValidator<Testimonial> _validator) : ITestimonialService
{
    public async Task<BaseResult<object>> CreateAsync(CreateTestimonialDto TestimonialDto)
    {
        var Testimonial = TestimonialDto.Adapt<Testimonial>();
        var validationResult = await _validator.ValidateAsync(Testimonial);
        if (!validationResult.IsValid)
        {
            return BaseResult<object>.Fail(validationResult.Errors);
        }
        await TestimonialRepository.CreateAsync(Testimonial);
        var result = await unitOfWork.SaveChangesAsync();
        return result ? BaseResult<object>.Success(Testimonial) : BaseResult<object>.Fail("Create Failed");
    }

    public async Task<BaseResult<object>> DeleteAsync(int id)
    {
        var Testimonial = await TestimonialRepository.GetByIdAsync(id);
        if (Testimonial is null)
        {
            return BaseResult<object>.Fail("Testimonial Not Found");
        }

        TestimonialRepository.Delete(Testimonial);
        var result = await unitOfWork.SaveChangesAsync();
        return result ? BaseResult<object>.Success() : BaseResult<object>.Fail("Delete Failed");

    }

    public async Task<BaseResult<List<ResultTestimonialDto>>> GetAllAsync()
    {
        var Testimonials = await TestimonialRepository.GetAllAsync();
        var mappedValue = Testimonials.Adapt<List<ResultTestimonialDto>>();
        return BaseResult<List<ResultTestimonialDto>>.Success(mappedValue);
    }

    public async Task<BaseResult<ResultTestimonialDto>> GetByIdAsync(int id)
    {
        var Testimonial = await TestimonialRepository.GetByIdAsync(id);
        if (Testimonial is null)
        {
            return BaseResult<ResultTestimonialDto>.Fail("Testimonial Not Found");
        }
        var mappedResult = Testimonial.Adapt<ResultTestimonialDto>();
        return BaseResult<ResultTestimonialDto>.Success(mappedResult);
    }

    public async Task<BaseResult<object>> UpdateAsync(UpdateTestimonialDto TestimonialDto)
    {
        var Testimonial = TestimonialDto.Adapt<Testimonial>();
        var validationResult = await _validator.ValidateAsync(Testimonial);
        if (!validationResult.IsValid)
        {
            return BaseResult<object>.Fail(validationResult.Errors);
        }
        TestimonialRepository.Update(Testimonial);
        var result = await unitOfWork.SaveChangesAsync();
        return result ? BaseResult<object>.Success() : BaseResult<object>.Fail("Update Failed");

    }
}