using LeaveManagement.Api.Application.DTOs;

namespace LeaveManagement.Api.Application.Services.Interfaces;

public interface ILeaveRequestService
{
    Task<LeaveRequestResponseDto> CreateAsync(CreateLeaveRequestDto dto);

    Task<PagedResultDto<LeaveRequestResponseDto>> GetAllAsync(LeaveRequestQueryDto query);
    Task<List<LeaveRequestResponseDto>> GetPendingAsync();

    Task<LeaveRequestResponseDto?> GetByIdAsync(int id);

    Task ApproveAsync(int id, LeaveActionDto dto);

    Task RejectAsync(int id, LeaveActionDto dto);

    Task UpdateAsync(int id, UpdateLeaveRequestDto dto);

    Task CancelAsync(int id);

    Task<List<LeaveActionHistoryResponseDto>> GetHistoryAsync(int leaveRequestId);
    Task DeleteAsync(int id);
}