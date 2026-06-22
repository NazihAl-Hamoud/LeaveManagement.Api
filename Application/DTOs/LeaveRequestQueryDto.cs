using LeaveManagement.Api.Domain.Enums;

namespace LeaveManagement.Api.Application.DTOs;

public class LeaveRequestQueryDto
{
    public int PageNumber { get; set; } = 1;

    public int PageSize { get; set; } = 10;

    public LeaveStatus? Status { get; set; }

    public int? EmployeeId { get; set; }

    public string? SortBy { get; set; } = "CreatedAt";

    public string? SortDirection { get; set; } = "desc";
}