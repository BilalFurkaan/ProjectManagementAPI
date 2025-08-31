namespace ProjectManagement.Domain.Entities;

public class Company: BaseEntity, ISoftDelete
{
    public string Name { get; set; }
    public string Address { get; set; }
    public string PhoneNumber { get; set; }
    public string Sector { get; set; }
    public int FoundedYear { get; set; }
}