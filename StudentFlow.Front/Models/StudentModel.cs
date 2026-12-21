namespace StudentFlow.Front.Models;

public class StudentModel
{
    public int Id { get; set; }
    public string FullName { get; set; } = "";
    public DateTime? BirthDate { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public string? Address { get; set; }
    public string? PreviousEducation { get; set; }
    public string? PreviousInstitution { get; set; }
    public string Faculty { get; set; } = "";
    public string Specialty { get; set; } = "";
    public string GroupName { get; set; } = "";
    public int Course { get; set; } = 1;
    public string StudyForm { get; set; } = "Очная";
    public DateTime AdmissionDate { get; set; } = DateTime.Today;
    public string Status { get; set; } = "Обучается";
    public string? Notes { get; set; }
}
