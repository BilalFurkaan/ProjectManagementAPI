namespace ProjectManagement.Domain.Entities;

public class Employee: BaseEntity, ISoftDelete
{
    public string FullName { get; set; }
    public string Email { get; set; }
    public string PhoneNumber { get; set; }
    public string Address{ get; set; }
    public bool IsActive { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public Guid PositionId { get; set; }
    public Guid DepartmentId { get; set; }
    public Guid CompanyId { get; set; }
}