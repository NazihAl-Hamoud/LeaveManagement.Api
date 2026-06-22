using LeaveManagement.Api.Application.DTOs;

namespace LeaveManagement.Api.Application.Services.Interfaces;

public interface IEmployeeService
{
    Task<EmployeeResponseDto> CreateAsync(CreateEmployeeDto dto);

    Task<List<EmployeeResponseDto>> GetAllAsync();

    Task<EmployeeResponseDto?> GetByIdAsync(int id);
}