using Arkitektur.Entity.Entities.Common;

namespace Arkitektur.Entity.Entities;

public class Social: BaseEntity
{
    public string Title { get; set; }
    public string Icon { get; set; }
    public string Url { get; set; }
}