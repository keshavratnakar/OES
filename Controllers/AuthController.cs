using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlineExamSystem.Data;
using OnlineExamSystem.Dtos.Authentication;
using OnlineExamSystem.Dtos.User;
using OnlineExamSystem.Models;
using OnlineExamSystem.Service;

namespace OnlineExamSystem.Controllers
{
        [Route("api/[controller]")]
        [ApiController]
        public class AuthController : ControllerBase
        {
            private readonly OnlineExamDbContext _context;
            private readonly IAuthService _authService;

            public AuthController(OnlineExamDbContext context, IAuthService authService)
            {
                _context = context;
                _authService = authService;
            }

            // POST: api/Auth/signup
            [HttpPost("signup")]
            public async Task<ActionResult<AuthResponseDto>> Signup([FromBody] SignupDto dto)
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                // Validate role
                var validRoles = new[] { "student", "teacher", "admin" };
                if (!validRoles.Contains(dto.Role.ToLower()))
                    return BadRequest(new { message = "Invalid role. Must be student, teacher, or admin" });

                // Check if email already exists
                var existingUser = await _context.Users
                    .FirstOrDefaultAsync(u => u.Email.ToLower() == dto.Email.ToLower());

                if (existingUser != null)
                    return BadRequest(new { message = "Email already registered" });

                // Hash password
                var passwordHash = _authService.HashPassword(dto.Password);

                // Create user
                var user = new User
                {
                    Username = dto.Name,
                    Email = dto.Email.ToLower(),
                    PasswordHash = passwordHash,
                    Role = dto.Role.ToLower(),
                };

                _context.Users.Add(user);
                await _context.SaveChangesAsync();

                // Generate JWT token
                var token = _authService.GenerateJwtToken(user.Id, user.Email, user.Role);

                var response = new AuthResponseDto
                {
                    UserId = user.Id,
                    Name = user.Username,
                    Email = user.Email,
                    Role = user.Role,
                    Token = token,
                };

                return Ok(response);
            }

            // POST: api/Auth/login
            [HttpPost("login")]
            public async Task<ActionResult<AuthResponseDto>> Login([FromBody] LoginDto dto)
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                // Find user by email
                var user = await _context.Users
                    .FirstOrDefaultAsync(u => u.Email.ToLower() == dto.Email.ToLower());

                if (user == null)
                    return Unauthorized(new { message = "Invalid email or password" });

                // Check if account is active
                //if (!user.IsActive)
                //    return Unauthorized(new { message = "Account is deactivated. Please contact administrator" });

                // Verify password
                if (!_authService.VerifyPassword(dto.Password, user.PasswordHash))
                    return Unauthorized(new { message = "Invalid email or password" });

                // Generate JWT token
                var token = _authService.GenerateJwtToken(user.Id, user.Email, user.Role);

                var response = new AuthResponseDto
                {
                    UserId = user.Id,
                    Name = user.Username,
                    Email = user.Email,
                    Role = user.Role,
                    Token = token,
                  
                };

                return Ok(response);
            }

            // POST: api/Auth/login/student
            [HttpPost("login/student")]
            public async Task<ActionResult<AuthResponseDto>> StudentLogin([FromBody] LoginDto dto)
            {
                var user = await _context.Users
                    .FirstOrDefaultAsync(u => u.Email.ToLower() == dto.Email.ToLower() && u.Role == "student");

                if (user == null || !_authService.VerifyPassword(dto.Password, user.PasswordHash))
                    return Unauthorized(new { message = "Invalid student credentials" });

                //if (!user.IsActive)
                //    return Unauthorized(new { message = "Account is deactivated" });

                var token = _authService.GenerateJwtToken(user.Id, user.Email, user.Role);

                return Ok(new AuthResponseDto
                {
                    UserId = user.Id,
                    Name = user.Username,
                    Email = user.Email,
                    Role = user.Role,
                    Token = token,
                   
                });
            }

            // POST: api/Auth/login/teacher
            [HttpPost("login/teacher")]
            public async Task<ActionResult<AuthResponseDto>> TeacherLogin([FromBody] LoginDto dto)
            {
                var user = await _context.Users
                    .FirstOrDefaultAsync(u => u.Email.ToLower() == dto.Email.ToLower() && u.Role == "teacher");

                if (user == null || !_authService.VerifyPassword(dto.Password, user.PasswordHash))
                    return Unauthorized(new { message = "Invalid teacher credentials" });

                //if (!user.IsActive)
                //    return Unauthorized(new { message = "Account is deactivated" });

                var token = _authService.GenerateJwtToken(user.Id, user.Email, user.Role);

                return Ok(new AuthResponseDto
                {
                    UserId = user.Id,
                    Name = user.Username,
                    Email = user.Email,
                    Role = user.Role,
                    Token = token,
                   
                });
            }

            // POST: api/Auth/login/admin
            [HttpPost("login/admin")]
            public async Task<ActionResult<AuthResponseDto>> AdminLogin([FromBody] LoginDto dto)
            {
                var user = await _context.Users
                    .FirstOrDefaultAsync(u => u.Email.ToLower() == dto.Email.ToLower() && u.Role == "admin");

                if (user == null || !_authService.VerifyPassword(dto.Password, user.PasswordHash))
                    return Unauthorized(new { message = "Invalid admin credentials" });

                //if (!user.IsActive)
                //    return Unauthorized(new { message = "Account is deactivated" });

                var token = _authService.GenerateJwtToken(user.Id, user.Email, user.Role);

                return Ok(new AuthResponseDto
                {
                    UserId = user.Id,
                    Name = user.Username,
                    Email = user.Email,
                    Role = user.Role,
                    Token = token,
                   
                });
            }

            // GET: api/Auth/me
            [HttpGet("me")]
            public async Task<ActionResult<UserDto>> GetCurrentUser()
            {
                // Get user ID from JWT token claims
                var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

                if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
                    return Unauthorized(new { message = "Invalid token" });

                var user = await _context.Users.FindAsync(userId);

                if (user == null)
                    return NotFound(new { message = "User not found" });

                return Ok(new UserDto
                {
                    Id = user.Id,
                    Username = user.Username,
                    Email = user.Email,
                    Role = user.Role,
                });
            }
        }
    }
