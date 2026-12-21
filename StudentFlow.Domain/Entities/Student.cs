using System.ComponentModel.DataAnnotations;

namespace StudentFlow.Domain.Entities;

public class Student
{
    public int Id { get; set; }

    [Required, StringLength(160)]
    public string FullName { get; set; } = string.Empty;

    public DateTime? BirthDate { get; set; }

    [StringLength(30)]
    public string? Phone { get; set; }

    [EmailAddress, StringLength(120)]
    public string? Email { get; set; }

    [StringLength(220)]
    public string? Address { get; set; }

    [StringLength(80)]
    public string? PreviousEducation { get; set; }

    [StringLength(180)]
    public string? PreviousInstitution { get; set; }

    [StringLength(120)]
    public string Faculty { get; set; } = string.Empty;

    [StringLength(140)]
    public string Specialty { get; set; } = string.Empty;

    [StringLength(30)]
    public string GroupName { get; set; } = string.Empty;

    [Range(1, 6)]
    public int Course { get; set; } = 1;

    [StringLength(40)]
    public string StudyForm { get; set; } = "Очная";

    public DateTime AdmissionDate { get; set; } = DateTime.Today;

    [StringLength(40)]
    public string Status { get; set; } = "Обучается";

    [StringLength(1000)]
    public string? Notes { get; set; }
}
