namespace Course_Management_System.Controllers;

using ApplicationLayer.Abstract;
using ApplicationLayer.DTO;
using CourseManagementSystem.DomainLayer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class InstructorController : ControllerBase
{
    private readonly IInstructorService _svc;
    public InstructorController(IInstructorService svc) => _svc = svc;

    [HttpGet]
    public async Task<IActionResult> GetAll() =>
        Ok(await _svc.GetAllAsync());

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Get(int id)
    {
        var instructor = await _svc.GetByIdAsync(id);
        return instructor == null ? NotFound() : Ok(instructor);
    }

    [HttpPost]
    [Authorize(Roles = "Instructor")]
    public async Task<IActionResult> Post(InstructorAddDto dto)
    {
        var created = await _svc.CreateAsync(dto);
        return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
    }

    [HttpPut()]
    [Authorize(Roles = "Instructor")]
    public async Task<IActionResult> Put(InstructorUpdateDto dto)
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
