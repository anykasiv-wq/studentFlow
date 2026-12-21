using System.Net.Http.Json;
using StudentFlow.Front.Models;

namespace StudentFlow.Front.Services;

public class StudentApiClient
{
    private readonly HttpClient _http;
    public StudentApiClient(HttpClient http) => _http = http;

    public async Task<List<StudentModel>> GetStudentsAsync(string? search = null)
    {
        var url = "api/students";
        if (!string.IsNullOrWhiteSpace(search))
            url += "?search=" + Uri.EscapeDataString(search);
        return await _http.GetFromJsonAsync<List<StudentModel>>(url) ?? new();
    }

    public Task<StudentModel?> GetStudentAsync(int id) =>
        _http.GetFromJsonAsync<StudentModel>($"api/students/{id}");

    public async Task CreateAsync(StudentModel student)
    {
        var response = await _http.PostAsJsonAsync("api/students", student);
        response.EnsureSuccessStatusCode();
    }

    public async Task UpdateAsync(StudentModel student)
    {
        var response = await _http.PutAsJsonAsync($"api/students/{student.Id}", student);
        response.EnsureSuccessStatusCode();
    }

    public async Task DeleteAsync(int id)
    {
        var response = await _http.DeleteAsync($"api/students/{id}");
        response.EnsureSuccessStatusCode();
    }
}
