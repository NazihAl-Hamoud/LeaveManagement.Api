using LeaveManagement.Api.Application.DTOs;
using LeaveManagement.Api.Application.Services.Interfaces;
using LeaveManagement.Api.Domain.Entities;
using LeaveManagement.Api.Domain.Enums;
using LeaveManagement.Api.Infrastructure.Repositories.Interfaces;

namespace LeaveManagement.Api.Application.Services;

public class LeaveRequestService : ILeaveRequestService
{
    private readonly ILeaveRequestRepository _leaveRepository;
    private readonly IEmployeeRepository _employeeRepository;

    public LeaveRequestService(
        ILeaveRequestRepository leaveRepository,
        IEmployeeRepository employeeRepository)
    {
        _leaveRepository = leaveRepository;
        _employeeRepository = employeeRepository;
    }

    public async Task<LeaveRequestResponseDto> CreateAsync(CreateLeaveRequestDto dto)
    {
        var employee = await _employeeRepository.GetByIdAsync(dto.EmployeeId);

        if (employee == null)
            throw new Exception("لم يتم العثور على الموظف");

        var hasOverlap = await _leaveRepository.HasOverlappingRequestAsync(
    dto.EmployeeId,
    dto.StartDate,
    dto.EndDate);

        if (hasOverlap)
            throw new Exception("لدى الموظف بالفعل طلب إجازة متداخلة");

        var leaveRequest = new LeaveRequest
        {
            EmployeeId = dto.EmployeeId,
            StartDate = dto.StartDate,
            EndDate = dto.EndDate,
            Reason = dto.Reason,
            Status = LeaveStatus.Pending
        };

        await _leaveRepository.AddAsync(leaveRequest);
        await _leaveRepository.SaveChangesAsync();

        return MapToResponse(leaveRequest, employee.Name);
    }

    public async Task<PagedResultDto<LeaveRequestResponseDto>> GetAllAsync(
       LeaveRequestQueryDto query)
    {
        if (query.PageNumber <= 0)
            query.PageNumber = 1;

        if (query.PageSize <= 0)
            query.PageSize = 10;

        if (query.PageSize > 50)
            query.PageSize = 50;

        var result = await _leaveRepository.GetAllAsync(query);

        return new PagedResultDto<LeaveRequestResponseDto>
        {
            Items = result.Items
                .Select(x => MapToResponse(x, x.Employee.Name))
                .ToList(),

            TotalCount = result.TotalCount,
            PageNumber = query.PageNumber,
            PageSize = query.PageSize
        };
    }

    public async Task<List<LeaveRequestResponseDto>> GetPendingAsync()
    {
        var requests = await _leaveRepository.GetPendingAsync();

        return requests.Select(x => MapToResponse(x, x.Employee.Name)).ToList();
    }

    public async Task<LeaveRequestResponseDto?> GetByIdAsync(int id)
    {
        var request = await _leaveRepository.GetByIdAsync(id);

        if (request == null)
            return null;

        return MapToResponse(request, request.Employee.Name);
    }

    public async Task ApproveAsync(int id, LeaveActionDto dto)
    {
        var request = await _leaveRepository.GetByIdAsync(id);

        if (request == null)
            throw new Exception("لم يتم العثور على طلب الإجازة");

        if (request.Status != LeaveStatus.Pending)
            throw new Exception("لا يمكن الموافقة إلا على الطلبات المعلقة");

        request.Status = LeaveStatus.Approved;
        request.ReviewedAt = DateTime.UtcNow;

        request.ActionHistories.Add(new LeaveActionHistory
        {
            Action = "Approved",
            Comment = dto.Comment,
            CreatedBy = dto.CreatedBy
        });

        await _leaveRepository.SaveChangesAsync();
    }

    public async Task RejectAsync(int id, LeaveActionDto dto)
    {
        var request = await _leaveRepository.GetByIdAsync(id);

        if (request == null)
            throw new Exception("لم يتم العثور على طلب الإجازة");

        if (request.Status != LeaveStatus.Pending)
            throw new Exception("لا يمكن رفض سوى الطلبات المعلقة");

        request.Status = LeaveStatus.Rejected;
        request.ReviewedAt = DateTime.UtcNow;

        request.ActionHistories.Add(new LeaveActionHistory
        {
            Action = "Rejected",
            Comment = dto.Comment,
            CreatedBy = dto.CreatedBy
        });

        await _leaveRepository.SaveChangesAsync();
    }

    private static LeaveRequestResponseDto MapToResponse(
        LeaveRequest request,
        string employeeName)
    {
        return new LeaveRequestResponseDto
        {
            Id = request.Id,
            EmployeeId = request.EmployeeId,
            EmployeeName = employeeName,
            StartDate = request.StartDate,
            EndDate = request.EndDate,
            Reason = request.Reason,
            Status = request.Status,
            CreatedAt = request.CreatedAt,
            ReviewedAt = request.ReviewedAt
        };
    }


    public async Task UpdateAsync(int id, UpdateLeaveRequestDto dto)
    {
        var request = await _leaveRepository.GetByIdAsync(id);

        if (request == null)
            throw new Exception("لم يتم العثور على طلب الإجازة");

        if (request.Status != LeaveStatus.Pending)
            throw new Exception("لا يمكن تحديث سوى الطلبات المعلقة");

        request.StartDate = dto.StartDate;
        request.EndDate = dto.EndDate;
        request.Reason = dto.Reason;

        await _leaveRepository.SaveChangesAsync();
    }

    public async Task CancelAsync(int id)
    {
        var request = await _leaveRepository.GetByIdAsync(id);

        if (request == null)
            throw new Exception("لم يتم العثور على طلب الإجازة");

        if (request.Status == LeaveStatus.Approved)
            throw new Exception("لا يمكن إلغاء الطلبات الموافق عليها");

        request.Status = LeaveStatus.Canceled;

        request.ActionHistories.Add(new LeaveActionHistory
        {
            Action = "Canceled",
            Comment = "Request canceled",
            CreatedBy = request.EmployeeId
        });

        await _leaveRepository.SaveChangesAsync();
    }

    public async Task<List<LeaveActionHistoryResponseDto>> GetHistoryAsync(int leaveRequestId)
    {
        var request = await _leaveRepository.GetByIdAsync(leaveRequestId);

        if (request == null)
            throw new Exception("لم يتم العثور على طلب الإجازة");

        var history = await _leaveRepository.GetHistoryAsync(leaveRequestId);

        return history.Select(x => new LeaveActionHistoryResponseDto
        {
            Id = x.Id,
            LeaveRequestId = x.LeaveRequestId,
            Action = x.Action,
            Comment = x.Comment,
            CreatedAt = x.CreatedAt,
            CreatedBy = x.CreatedBy
        }).ToList();
    }

    public async Task DeleteAsync(int id)
    {
        var request = await _leaveRepository.GetByIdAsync(id);

        if (request == null)
            throw new Exception("لم يتم العثور على طلب الإجازة");

        if (request.Status == LeaveStatus.Approved)
            throw new Exception("لا يمكن حذف الطلبات الموافق عليها");

        await _leaveRepository.DeleteAsync(request);
        await _leaveRepository.SaveChangesAsync();
    }
}