namespace Course_Management_System.Controllers;

using ApplicationLayer.Abstract;
using ApplicationLayer.DTO;
using CourseManagementSystem.DomainLayer;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class EnrollmentController : ControllerBase
{
    private readonly IEnrollmentService _svc;
    public EnrollmentController(IEnrollmentService svc) => _svc = svc;

    [HttpGet]
    public async Task<IActionResult> GetAll() =>
        Ok(await _svc.GetAllAsync());

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Get(int id)
    {
        var enrollment = await _svc.GetByIdAsync(id);
        return enrollment == null ? NotFound() : Ok(enrollment);
    }

    [HttpPost]
    public async Task<IActionResult> Post(EnrollmentAddDto dto)
    {
        var created = await _svc.CreateAsync(dto);
        return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
    }

    [HttpPut()]
    public async Task<IActionResult> Put(EnrollmentUpdateDto dto)
    {
        await _svc.UpdateAsync(dto);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _svc.DeleteAsync(id);
        return NoContent();
    }
}
