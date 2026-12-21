using Microsoft.EntityFrameworkCore;
using StudentFlow.Domain.Entities;

namespace StudentFlow.Infrastructure.Data;

public class StudentContext : DbContext
{
    public StudentContext(DbContextOptions<StudentContext> options) : base(options) { }

    public DbSet<Student> Students => Set<Student>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<Student>(entity =>
        {
            entity.ToTable("Students");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.FullName).IsRequired().HasMaxLength(160);
            entity.Property(x => x.Faculty).IsRequired().HasMaxLength(120);
            entity.Property(x => x.Specialty).IsRequired().HasMaxLength(140);
            entity.Property(x => x.GroupName).IsRequired().HasMaxLength(30);
        });
    }
}
