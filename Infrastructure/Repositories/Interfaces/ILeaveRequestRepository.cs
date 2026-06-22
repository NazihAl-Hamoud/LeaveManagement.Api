using LeaveManagement.Api.Domain.Entities;
using LeaveManagement.Api.Application.DTOs;
namespace LeaveManagement.Api.Infrastructure.Repositories.Interfaces;

public interface ILeaveRequestRepository
{
    Task AddAsync(LeaveRequest leaveRequest);

    Task<LeaveRequest?> GetByIdAsync(int id);

    Task<(List<LeaveRequest> Items, int TotalCount)> GetAllAsync(LeaveRequestQueryDto query);
    Task<List<LeaveRequest>> GetPendingAsync();

    Task SaveChangesAsync();

    Task DeleteAsync(LeaveRequest leaveRequest);


    Task<List<LeaveActionHistory>> GetHistoryAsync(int leaveRequestId);

    Task<bool> HasOverlappingRequestAsync(
    int employeeId,
    DateOnly startDate,
    DateOnly endDate,
    int? excludeRequestId = null);

}