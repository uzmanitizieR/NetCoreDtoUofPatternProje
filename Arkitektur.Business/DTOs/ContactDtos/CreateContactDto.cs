namespace Arkitektur.Business.DTOs.ContactDtos;

public record CreateContactDto(string? Address, string? PhoneNumber, string? Email, string? MapUrl);
