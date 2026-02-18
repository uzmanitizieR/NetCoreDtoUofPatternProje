namespace Arkitektur.WebUI.DTOs.TeamDtos;

public class UpdateTeamDto
{
    public int Id { get; set; }
    public string? NameSurname { get; set; }
    public string? ImageUrl { get; set; }
    public string? Title { get; set; }
    public IFormFile? File { get; set; }
}