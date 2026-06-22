namespace LeaveManagement.Api.Application.DTOs;

public class LeaveActionHistoryResponseDto
{
    public int Id { get; set; }

    public int LeaveRequestId { get; set; }

    public string Action { get; set; } = string.Empty;

    public string? Comment { get; set; }

    public DateTime CreatedAt { get; set; }

    public int CreatedBy { get; set; }
}