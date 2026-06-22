using LeaveManagement.Api.Domain.Entities;

namespace LeaveManagement.Api.Infrastructure.Repositories.Interfaces;

public interface IEmployeeRepository
{
    Task<Employee?> GetByIdAsync(int id);

    Task<List<Employee>> GetAllAsync();

    Task AddAsync(Employee employee);

    Task<bool> EmailExistsAsync(string email);

    Task SaveChangesAsync();
}