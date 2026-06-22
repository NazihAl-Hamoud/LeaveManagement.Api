using LeaveManagement.Api.Domain.Entities;
using LeaveManagement.Api.Domain.Enums;
using LeaveManagement.Api.Infrastructure.Data;
using LeaveManagement.Api.Infrastructure.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using LeaveManagement.Api.Application.DTOs;
namespace LeaveManagement.Api.Infrastructure.Repositories;

public class LeaveRequestRepository : ILeaveRequestRepository
{
    private readonly AppDbContext _context;

    public LeaveRequestRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(LeaveRequest leaveRequest)
    {
        await _context.LeaveRequests.AddAsync(leaveRequest);
    }

    public async Task<LeaveRequest?> GetByIdAsync(int id)
    {
        return await _context.LeaveRequests
            .Include(x => x.Employee)
            .FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<(List<LeaveRequest> Items, int TotalCount)> GetAllAsync(
      LeaveRequestQueryDto query)
    {
        var leaveRequests = _context.LeaveRequests
            .Include(x => x.Employee)
            .AsQueryable();

        if (query.Status.HasValue)
        {
            leaveRequests = leaveRequests
                .Where(x => x.Status == query.Status.Value);
        }

        if (query.EmployeeId.HasValue)
        {
            leaveRequests = leaveRequests
                .Where(x => x.EmployeeId == query.EmployeeId.Value);
        }

        leaveRequests = query.SortBy?.ToLower() switch
        {
            "startdate" => query.SortDirection?.ToLower() == "asc"
                ? leaveRequests.OrderBy(x => x.StartDate)
                : leaveRequests.OrderByDescending(x => x.StartDate),

            "enddate" => query.SortDirection?.ToLower() == "asc"
                ? leaveRequests.OrderBy(x => x.EndDate)
                : leaveRequests.OrderByDescending(x => x.EndDate),

            "status" => query.SortDirection?.ToLower() == "asc"
                ? leaveRequests.OrderBy(x => x.Status)
                : leaveRequests.OrderByDescending(x => x.Status),

            _ => query.SortDirection?.ToLower() == "asc"
                ? leaveRequests.OrderBy(x => x.CreatedAt)
                : leaveRequests.OrderByDescending(x => x.CreatedAt)
        };

        var totalCount = await leaveRequests.CountAsync();

        var items = await leaveRequests
            .Skip((query.PageNumber - 1) * query.PageSize)
            .Take(query.PageSize)
            .ToListAsync();

        return (items, totalCount);
    }

    public async Task<List<LeaveRequest>> GetPendingAsync()
    {
        return await _context.LeaveRequests
            .Include(x => x.Employee)
            .Where(x => x.Status == LeaveStatus.Pending)
            .ToListAsync();
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }

  


    public async Task<List<LeaveActionHistory>> GetHistoryAsync(int leaveRequestId)
    {
        return await _context.LeaveActionHistories
            .Where(x => x.LeaveRequestId == leaveRequestId)
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync();
    }

    public async Task<bool> HasOverlappingRequestAsync(
    int employeeId,
    DateOnly startDate,
    DateOnly endDate,
    int? excludeRequestId = null)
    {
        return await _context.LeaveRequests.AnyAsync(x =>
            x.EmployeeId == employeeId &&
            (x.Status == LeaveStatus.Pending || x.Status == LeaveStatus.Approved) &&
            (!excludeRequestId.HasValue || x.Id != excludeRequestId.Value) &&
            startDate <= x.EndDate &&
            endDate >= x.StartDate);
    }

    public Task DeleteAsync(LeaveRequest leaveRequest)
    {
        _context.LeaveRequests.Remove(leaveRequest);
        return Task.CompletedTask;
    }
}