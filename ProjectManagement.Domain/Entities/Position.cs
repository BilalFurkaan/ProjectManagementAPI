
namespace ProjectManagement.Domain.Entities;

public class Position: BaseEntity, ISoftDelete
{
    public string Name { get; set; }
    public string Description { get; set; }
    public Guid DepartmentId { get; set; }
    
}