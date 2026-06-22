namespace LeaveManagement.Api.Application.DTOs;

public class CreateLeaveRequestDto
{
    public int EmployeeId { get; set; }

    public DateOnly StartDate { get; set; }

    public DateOnly EndDate { get; set; }

    public string Reason { get; set; } = string.Empty;
}