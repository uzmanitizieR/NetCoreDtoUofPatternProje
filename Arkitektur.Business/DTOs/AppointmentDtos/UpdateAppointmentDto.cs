using Arkitektur.Entity.Enums;

namespace Arkitektur.Business.DTOs.AppointmentDtos;

public record UpdateAppointmentDto(int Id,
    string NameSurname,
    string Email,
    string PhoneNumber,
    string ServiceName,
    DateTime AppointmentDate,
    string Message,
    AppointmentStatus Status);