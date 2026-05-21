using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MyScalar1.Auth.Models;
using MyScalar1.Auth.Service.IService;
using MyScalar1.Auth.Services;

namespace MyScalar1.Auth.Controllers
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
        /// Register a new user
        /// </summary>
        /// <param name="model">Registration details</param>
        /// <returns>Response with user details and assigned role</returns>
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
        /// <param name="email">User email</param>
        /// <param name="isAdmin">true for Admin role, false for Customer role</param>
        /// <returns>Response confirming role assignment</returns>
        [HttpPost("assign-role")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ResponseDTO>> AssignRole([FromQuery] string email, [FromQuery] bool isAdmin)
        {
            if (string.IsNullOrEmpty(email))
            {
                return BadRequest(new ResponseDTO
                {
                    IsSuccess = false,
                    Message = "Email is required"
                });
            }

            var result = await _authService.AssignRoleAsync(email, isAdmin);

            if (result.IsSuccess)
            {
                return Ok(result);
            }

            return BadRequest(result);
        }
    }
}
