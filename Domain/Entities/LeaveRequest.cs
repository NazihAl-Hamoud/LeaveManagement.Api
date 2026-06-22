using LeaveManagement.Api.Domain.Enums;

namespace LeaveManagement.Api.Domain.Entities;

public class LeaveRequest
{
    public int Id { get; set; }

    public int EmployeeId { get; set; }

    public DateOnly StartDate { get; set; }

    public DateOnly EndDate { get; set; }

    public string Reason { get; set; } = string.Empty;

    public LeaveStatus Status { get; set; } = LeaveStatus.Pending;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? ReviewedAt { get; set; }

    public Employee Employee { get; set; } = null!;

    public ICollection<LeaveActionHistory> ActionHistories { get; set; } = new List<LeaveActionHistory>();
}