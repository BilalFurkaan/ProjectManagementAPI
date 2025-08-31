using System.ComponentModel.DataAnnotations;

namespace ProjectManagement.Domain.Entities;

public abstract class BaseEntity
{
    public Guid Id { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public DateTime? UpdatedAtUtc { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    [Timestamp]
    public byte[]? RowVersion { get; set; }
}
public interface ISoftDelete
{
    public DateTime? DeletedAtUtc { get; set; }
}