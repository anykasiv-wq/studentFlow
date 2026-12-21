using StudentFlow.Domain.Entities;

namespace StudentFlow.Infrastructure.Repositories;

public interface IStudentRepository
{
    Task<List<Student>> GetAllAsync(string? search = null);
    Task<Student?> GetByIdAsync(int id);
    Task<Student> AddAsync(Student student);
    Task<bool> UpdateAsync(Student student);
    Task<bool> DeleteAsync(int id);
}
