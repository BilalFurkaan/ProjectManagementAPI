using ProjectManagement.Domain.Enums;
using TaskStatus = ProjectManagement.Domain.Enums.TaskStatus;

namespace ProjectManagement.Domain.Entities;

public class ProjectTask: BaseEntity, ISoftDelete
{
 public string Title { get; set; }
 public string Description { get; set; }
 public TaskStatus Status { get; set; }
 public DateTime StartDate { get; set; }
 public DateTime? EndDate { get; set; }
 public DateTime DueDate { get; set; }
 public TaskPriority Priority { get; set; }
 public Guid ProjectId { get; set; }
 public Guid AssignedTo { get; set; }
 public Guid CreatedBy { get; set; }
}