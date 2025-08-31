namespace ProjectManagement.Domain.Entities;

public class Department: BaseEntity, ISoftDelete
{
    public string Name { get; set; }
    public Guid CompanyId { get; set; }
    
}