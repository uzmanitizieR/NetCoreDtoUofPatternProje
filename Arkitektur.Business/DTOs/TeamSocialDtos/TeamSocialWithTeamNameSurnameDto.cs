using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Arkitektur.Business.DTOs.TeamDtos;

namespace Arkitektur.Business.DTOs.TeamSocialDtos;

public class TeamSocialWithTeamNameSurnameDto
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string Icon { get; set; }
    public string Url { get; set; }
    public int TeamId { get; set; }
    public TeamDto Team { get; set; }
}