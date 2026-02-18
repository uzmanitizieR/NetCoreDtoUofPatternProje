namespace Arkitektur.WebUI.DTOs.TeamDtos;

public class CreateTeamDto
{
    public string? NameSurname { get; set; }
    public string? ImageUrl { get; set; }
    public string? Title { get; set; }
    public IFormFile? File { get; set; }
}