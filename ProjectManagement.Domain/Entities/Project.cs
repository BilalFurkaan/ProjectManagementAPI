using ProjectManagement.Domain.Enums;

namespace ProjectManagement.Domain.Entities;

public class Project: BaseEntity, ISoftDelete
{
    public string Name { get; set; }
    public string Description { get; set; }
    public ProjectStatus Status  { get; set; }
    public string Area { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public Guid DepartmentId { get; set; }
    
}