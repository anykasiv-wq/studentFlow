using Microsoft.AspNetCore.Mvc;
using StudentFlow.Domain.Entities;
using StudentFlow.Infrastructure.Repositories;

namespace StudentFlow.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StudentsController : ControllerBase
{
    private readonly IStudentRepository _repository;

    public StudentsController(IStudentRepository repository)
    {
        _repository = repository;
    }

    // GET api/students?search=...
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Student>>> GetAll([FromQuery] string? search)
        => Ok(await _repository.GetAllAsync(search));

    // GET api/students/5
    [HttpGet("{id:int}")]
    public async Task<ActionResult<Student>> GetById(int id)
    {
        var student = await _repository.GetByIdAsync(id);
        return student is null ? NotFound() : Ok(student);
    }

    // POST api/students
    [HttpPost]
    public async Task<ActionResult<Student>> Create([FromBody] Student student)
    {
        student.Id = 0;
        var created = await _repository.AddAsync(student);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    // PUT api/students/5
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] Student student)
    {
        if (id != student.Id) return BadRequest("ID в адресе и объекте не совпадают.");
        return await _repository.UpdateAsync(student) ? NoContent() : NotFound();
    }

    // DELETE api/students/5
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
        => await _repository.DeleteAsync(id) ? NoContent() : NotFound();
}
