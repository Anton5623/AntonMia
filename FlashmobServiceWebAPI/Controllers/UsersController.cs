using Microsoft.AspNetCore.Mvc;
using FlashmobServiceWebAPI.Models;
using FlashmobServiceWebAPI.Services;
using System.ComponentModel.DataAnnotations;
using FlashmobServiceWebAPI.Models.Dtos;

namespace FlashmobServiceWebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly UserService _userService;
        private readonly IJwtService _jwtService;

        public UsersController(UserService userService, IJwtService jwtService)
        {
            _userService = userService;
            _jwtService = jwtService;
        }

        /// <summary>
        /// Логін користувача
        /// </summary>
        /// <param name="loginRequest">Дані для логіну</param>
        /// <returns>JWT токен</returns>
        [HttpPost("login")]
        [ProducesResponseType(200)]
        [ProducesResponseType(401)]
        public async Task<ActionResult> Login([FromBody] LoginRequest loginRequest)
        {
            try
            {
                var user = await _userService.GetUserByEmailAsync(loginRequest.Email);
                if (user == null)
                {
                    return Unauthorized("Невірний email або пароль.");
                }

                if (user.Password != loginRequest.Password)
                {
                    return Unauthorized("Невірний email або пароль.");
                }

                var token = _jwtService.GenerateToken(user.Id, user.Email);
                return Ok(new
                {
                    Token = token,
                    UserId = user.Id,
                    Email = user.Email,
                    Message = "Успішний вхід"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Помилка сервера: {ex.Message}");
            }
        }

        /// <summary>
        /// Реєстрація нового користувача
        /// </summary>
        /// <param name="registerRequest">Дані для реєстрації</param>
        /// <returns>Створений користувач</returns>
        [HttpPost("register")]
        [ProducesResponseType(200)]
        [ProducesResponseType(400)]
        public async Task<ActionResult> Register([FromBody] RegisterRequest registerRequest)
        {
            try
            {
                // Перевірка, чи існує користувач з таким email
                var existingUser = await _userService.GetUserByEmailAsync(registerRequest.Email);
                if (existingUser != null)
                {
                    return BadRequest("Користувач з таким email вже існує.");
                }

                // Створення нового користувача
                var newUser = new User
                {
                    Name = registerRequest.Name,
                    Email = registerRequest.Email,
                    Password = registerRequest.Password, // У реальному додатку пароль має бути захешований
                    Phone = registerRequest.Phone,
                    CreatedAt = DateTime.UtcNow
                };

                var createdUser = await _userService.CreateUserAsync(newUser);

                // Генерація токена для автоматичного логіну після реєстрації
                var token = _jwtService.GenerateToken(createdUser.Id, createdUser.Email);

                return Ok(new
                {
                    Token = token,
                    UserId = createdUser.Id,
                    Email = createdUser.Email,
                    Name = createdUser.Name,
                    Message = "Користувач успішно зареєстрований"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Помилка сервера: {ex.Message}");
            }
        }

        // GET: api/users
        [HttpGet]
        public async Task<ActionResult<IEnumerable<User>>> GetUsers()
        {
            try
            {
                var users = await _userService.GetAllUsersAsync();
                return Ok(users);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Помилка сервера: {ex.Message}");
            }
        }

        // GET: api/users/5
        [HttpGet("{id}")]
        public async Task<ActionResult<User>> GetUser(string id)
        {
            try
            {
                var user = await _userService.GetUserByIdAsync(id);
                if (user == null)
                    return NotFound($"Користувача з ID {id} не знайдено");

                return Ok(user);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Помилка сервера: {ex.Message}");
            }
        }

        // POST: api/users
        [HttpPost]
        public async Task<ActionResult<User>> CreateUser(User user)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var createdUser = await _userService.CreateUserAsync(user);
                return CreatedAtAction(nameof(GetUser), new { id = createdUser.Id }, createdUser);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Помилка сервера: {ex.Message}");
            }
        }

        // PUT: api/users/5
        [HttpPut("{id}")]
        public async Task<ActionResult<User>> UpdateUser(string id, User user)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var updatedUser = await _userService.UpdateUserAsync(id, user);
                if (updatedUser == null)
                    return NotFound($"Користувача з ID {id} не знайдено");

                return Ok(updatedUser);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Помилка сервера: {ex.Message}");
            }
        }

        // DELETE: api/users/5
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteUser(string id)
        {
            try
            {
                var result = await _userService.DeleteUserAsync(id);
                if (!result)
                    return NotFound($"Користувача з ID {id} не знайдено");

                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Помилка сервера: {ex.Message}");
            }
        }
    }
}