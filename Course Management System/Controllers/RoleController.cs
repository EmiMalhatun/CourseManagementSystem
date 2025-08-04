using ApplicationLayer.Abstract;
using ApplicationLayer.DTO;
using Microsoft.AspNetCore.Mvc;

namespace Course_Management_System.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RoleController : ControllerBase
    {
        private readonly IRoleService _roleService;

        public RoleController(IRoleService roleService)
        {
            _roleService = roleService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var roles = await _roleService.GetAllAsync();
            return Ok(roles);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var role = await _roleService.GetByIdAsync(id);
            return role == null
                ? NotFound()
                : Ok(role);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] RoleAddDto dto)
        {
            var created = await _roleService.CreateAsync(dto);
            return CreatedAtAction(
                nameof(GetById),
                new { id = created.Id },
                created
            );
        }

        [HttpPut()]
        public async Task<IActionResult> Update( [FromBody] RoleUpdateDto dto)
        {
            await _roleService.UpdateAsync( dto);
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _roleService.DeleteAsync(id);
            return NoContent();
        }
    }
}
