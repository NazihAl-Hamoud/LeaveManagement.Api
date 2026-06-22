namespace LeaveManagement.Api.Domain.Entities;

public class LeaveActionHistory
{
    public int Id { get; set; }

    public int LeaveRequestId { get; set; }

    public string Action { get; set; } = string.Empty;

    public string? Comment { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public int CreatedBy { get; set; }

    public LeaveRequest LeaveRequest { get; set; } = null!;
}