using Microsoft.AspNetCore.Mvc;
using FlashmobServiceWebAPI.Models;
using FlashmobServiceWebAPI.Services;

namespace FlashmobServiceWebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FlashmobsController : ControllerBase
    {
        private readonly UserService _userService;

        public FlashmobsController(UserService userService)
        {
            _userService = userService;
        }

        // GET: api/flashmobs
        [HttpGet]
        public async Task<IActionResult> GetFlashmobs()
        {
            var users = await _userService.GetAllUsersAsync();
            return Ok(users);
        }

        // GET: api/flashmobs/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetFlashmob(string id)
        {
            var user = await _userService.GetUserByIdAsync(id);
            if (user == null)
                return NotFound($"Користувач з ID {id} не знайдено");

            return Ok(user);
        }

        // POST: api/flashmobs
        [HttpPost]
        public async Task<IActionResult> CreateFlashmob(User user)
        {
            try
            {
                var createdUser = await _userService.CreateUserAsync(user);
                return CreatedAtAction(nameof(GetFlashmob), new { id = createdUser.Id }, createdUser);
            }
            catch (Exception ex)
            {
                return BadRequest($"Помилка при створенні: {ex.Message}");
            }
        }

        // PUT: api/flashmobs/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateFlashmob(string id, User user)
        {
            try
            {
                var updatedUser = await _userService.UpdateUserAsync(id, user);
                if (updatedUser == null)
                    return NotFound($"Користувач з ID {id} не знайдено");

                return Ok(updatedUser);
            }
            catch (Exception ex)
            {
                return BadRequest($"Помилка при оновленні: {ex.Message}");
            }
        }

        // DELETE: api/flashmobs/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteFlashmob(string id)
        {
            var result = await _userService.DeleteUserAsync(id);
            if (!result)
                return NotFound($"Користувач з ID {id} не знайдено");

            return NoContent();
        }
    }
}