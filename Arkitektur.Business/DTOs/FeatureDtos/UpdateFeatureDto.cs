namespace Arkitektur.Business.DTOs.FeatureDtos;

public record UpdateFeatureDto(int Id, string? Title, string? Description, string? BackgroundImage, string? Icon);
