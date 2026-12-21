using Microsoft.EntityFrameworkCore;
using StudentFlow.Domain.Entities;
using StudentFlow.Infrastructure.Data;

namespace StudentFlow.Infrastructure.Repositories;

public class StudentRepository : IStudentRepository
{
    private readonly StudentContext _context;

    public StudentRepository(StudentContext context)
    {
        _context = context;
    }


    public async Task<List<Student>> GetAllAsync(string? search = null)
    {
        var students = await _context.Students
            .AsNoTracking()
            .ToListAsync();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var terms = search
                .Trim()
                .ToLowerInvariant()
                .Split(' ', StringSplitOptions.RemoveEmptyEntries);

            students = students.Where(s =>
            {
                var searchableWords = string.Join(" ",
                    s.FullName ?? "",
                    s.GroupName ?? "",
                    s.Specialty ?? "",
                    s.Email ?? "",
                    s.Faculty ?? ""
                )
                .Split(
                    new[] { ' ', '-', '_', '.', '@' },
                    StringSplitOptions.RemoveEmptyEntries
                );

                return terms.All(term =>
                    searchableWords.Any(word =>
                        word.StartsWith(
                            term,
                            StringComparison.OrdinalIgnoreCase
                        )
                    )
                );
            }).ToList();
        }

        return students
            .OrderBy(s => s.FullName)
            .ToList();
    }
    public Task<Student?> GetByIdAsync(int id) =>
        _context.Students.AsNoTracking().FirstOrDefaultAsync(s => s.Id == id);

    public async Task<Student> AddAsync(Student student)
    {
        _context.Students.Add(student);
        await _context.SaveChangesAsync();
        return student;
    }

    public async Task<bool> UpdateAsync(Student student)
    {
        var existing = await _context.Students.FindAsync(student.Id);
        if (existing is null) return false;

        _context.Entry(existing).CurrentValues.SetValues(student);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var student = await _context.Students.FindAsync(id);
        if (student is null) return false;

        _context.Students.Remove(student);
        await _context.SaveChangesAsync();
        return true;
    }
}
