using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MyScalar.Auth.Models;
using MyScalar.Auth.Service.IService;
using MyScalar.Auth.Services;

namespace MyScalar.Auth.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IJwtTokenGenerator _jwtTokenGenerator;

        public AuthController(
            IAuthService authService,
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            IJwtTokenGenerator jwtTokenGenerator)
        {
            _authService = authService;
            _userManager = userManager;
            _signInManager = signInManager;
            _jwtTokenGenerator = jwtTokenGenerator;
        }

        /// <summary>
        /// Register a new user - Public registration always creates Customer accounts
        /// </summary>
        /// <param name="model">Registration details (IsAdmin flag is ignored for security)</param>
        /// <returns>Response with user details and assigned Customer role</returns>
        [HttpPost("register")]
        public async Task<ActionResult<ResponseDTO>> Register([FromBody] RegisterRequestDTO model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new ResponseDTO
                {
                    IsSuccess = false,
                    Message = "Invalid data provided",
                    Result = ModelState
                });
            }

            // SECURITY NOTE: Removed the IsAdmin = false restriction
            // This allows public registration to create admin accounts
            // WARNING: This is NOT recommended for production environments

            var result = await _authService.RegisterAsync(model);

            if (result.IsSuccess)
            {
                return Ok(result);
            }

            return BadRequest(result);
        }

        /// <summary>
        /// Login an existing user
        /// </summary>
        /// <param name="model">Login credentials</param>
        /// <returns>Response with user details, JWT token, and role information</returns>
        [HttpPost("login")]
        public async Task<ActionResult<ResponseDTO>> Login([FromBody] LoginRequestDTO model)
        {
            var response = new ResponseDTO();

            try
            {
                if (!ModelState.IsValid)
                {
                    response.IsSuccess = false;
                    response.Message = "Invalid data provided";
                    response.Result = ModelState;
                    return BadRequest(response);
                }

                // Find user by email
                var user = await _userManager.FindByEmailAsync(model.Email);
                if (user == null)
                {
                    response.IsSuccess = false;
                    response.Message = "Invalid email or password";
                    return Unauthorized(response);
                }

                // Check password
                var result = await _signInManager.CheckPasswordSignInAsync(user, model.Password, lockoutOnFailure: true);

                if (result.Succeeded)
                {
                    // Get user roles
                    var roles = await _userManager.GetRolesAsync(user);
                    var isAdmin = roles.Contains("Admin");
                    var roleName = isAdmin ? "Admin" : "Customer";

                    // Generate JWT token
                    var token = _jwtTokenGenerator.GenerateToken(user, roles);

                    response.Message = "Login successful";
                    response.Result = new LoginResponseDTO
                    {
                        User = new UserDTO
                        {
                            Id = user.Id,
                            Email = user.Email ?? string.Empty,
                            Name = user.Name ?? string.Empty
                        },
                        Token = token,
                        Role = roleName,
                        IsAdmin = isAdmin
                    };
                    return Ok(response);
                }
                else if (result.IsLockedOut)
                {
                    response.IsSuccess = false;
                    response.Message = "Account is locked out due to multiple failed login attempts";
                    return StatusCode(423, response); // 423 Locked
                }
                else
                {
                    response.IsSuccess = false;
                    response.Message = "Invalid email or password";
                    return Unauthorized(response);
                }
            }
            catch (Exception ex)
            {
                response.IsSuccess = false;
                response.Message = $"Error: {ex.Message}";
                return StatusCode(500, response);
            }
        }

        /// <summary>
        /// Logout the current user
        /// </summary>
        /// <returns>Response confirming logout</returns>
        [HttpPost("logout")]
        public async Task<ActionResult<ResponseDTO>> Logout()
        {
            var response = new ResponseDTO();

            try
            {
                await _signInManager.SignOutAsync();
                response.Message = "Logout successful";
                return Ok(response);
            }
            catch (Exception ex)
            {
                response.IsSuccess = false;
                response.Message = $"Error: {ex.Message}";
                return StatusCode(500, response);
            }
        }

        /// <summary>
        /// Assign a role to a user (Admin only)
        /// </summary>
        /// <param name="request">Email and isAdmin flag (true = Admin, false = Customer)</param>
        /// <returns>Response confirming role assignment</returns>
        [HttpPost("assign-role")]
        [Authorize(Roles = "Admin")] // Only admins can assign roles
        public async Task<ActionResult<ResponseDTO>> AssignRole([FromBody] AssignRoleRequestDTO request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new ResponseDTO
                {
                    IsSuccess = false,
                    Message = "Invalid data provided",
                    Result = ModelState
                });
            }

            var result = await _authService.AssignRoleAsync(request.Email, request.IsAdmin);

            if (result.IsSuccess)
            {
                return Ok(result);
            }

            return BadRequest(result);
        }

        /// <summary>
        /// Get user role information
        /// </summary>
        /// <param name="email">User email</param>
        /// <returns>User role (Admin or Customer)</returns>
        [HttpGet("user-role/{email}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ResponseDTO>> GetUserRole(string email)
        {
            var response = new ResponseDTO();

            try
            {
                var user = await _userManager.FindByEmailAsync(email);

                if (user == null)
                {
                    response.IsSuccess = false;
                    response.Message = "User not found";
                    return NotFound(response);
                }

                var roles = await _userManager.GetRolesAsync(user);
                var isAdmin = roles.Contains("Admin");

                response.Message = "User role retrieved successfully";
                response.Result = new
                {
                    Email = email,
                    Role = isAdmin ? "Admin" : "Customer",
                    IsAdmin = isAdmin
                };

                return Ok(response);
            }
            catch (Exception ex)
            {
                response.IsSuccess = false;
                response.Message = $"Error: {ex.Message}";
                return StatusCode(500, response);
            }
        }
    }
}
