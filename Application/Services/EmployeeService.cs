using LeaveManagement.Api.Application.DTOs;
using LeaveManagement.Api.Application.Services.Interfaces;
using LeaveManagement.Api.Domain.Entities;
using LeaveManagement.Api.Infrastructure.Repositories.Interfaces;

namespace LeaveManagement.Api.Application.Services;

public class EmployeeService : IEmployeeService
{
    private readonly IEmployeeRepository _repository;

    public EmployeeService(IEmployeeRepository repository)
    {
        _repository = repository;
    }

    public async Task<EmployeeResponseDto> CreateAsync(CreateEmployeeDto dto)
    {
        var emailExists =
            await _repository.EmailExistsAsync(dto.Email);

        if (emailExists)
            throw new Exception("البريد الإلكتروني موجود بالفعل");

        var employee = new Employee
        {
            Name = dto.Name,
            Email = dto.Email,
            Department = dto.Department,
            ManagerId = dto.ManagerId
        };

        await _repository.AddAsync(employee);

        await _repository.SaveChangesAsync();

        return new EmployeeResponseDto
        {
            Id = employee.Id,
            Name = employee.Name,
            Email = employee.Email,
            Department = employee.Department,
            ManagerId = employee.ManagerId
        };
    }

    public async Task<List<EmployeeResponseDto>> GetAllAsync()
    {
        var employees =
            await _repository.GetAllAsync();

        return employees.Select(x => new EmployeeResponseDto
        {
            Id = x.Id,
            Name = x.Name,
            Email = x.Email,
            Department = x.Department,
            ManagerId = x.ManagerId
        }).ToList();
    }

    public async Task<EmployeeResponseDto?> GetByIdAsync(int id)
    {
        var employee =
            await _repository.GetByIdAsync(id);

        if (employee == null)
            return null;

        return new EmployeeResponseDto
        {
            Id = employee.Id,
            Name = employee.Name,
            Email = employee.Email,
            Department = employee.Department,
            ManagerId = employee.ManagerId
        };
    }
}