using Microsoft.AspNetCore.Identity;
using MyScalar.Auth.Data;
using MyScalar.Auth.Models;
using MyScalar.Auth.Service.IService;
using MyScalar.Auth.Services;

namespace MyScalar.Auth.Service
{
    public class AuthService : IAuthService
    {
        private readonly AppDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly IJwtTokenGenerator _jwtTokenGenerator;

        public AuthService(
            AppDbContext context,
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager,
            IJwtTokenGenerator jwtTokenGenerator)
        {
            _context = context;
            _userManager = userManager;
            _roleManager = roleManager;
            _jwtTokenGenerator = jwtTokenGenerator;
        }

        public async Task<ResponseDTO> RegisterAsync(RegisterRequestDTO registerRequest)
        {
            try
            {
                // Check if user already exists
                var existingUser = await _userManager.FindByEmailAsync(registerRequest.Email);
                if (existingUser != null)
                {
                    return new ResponseDTO
                    {
                        IsSuccess = false,
                        Message = "User with this email already exists."
                    };
                }

                // Create new user
                var user = new ApplicationUser
                {
                    UserName = registerRequest.Email,
                    Email = registerRequest.Email,
                    Name = registerRequest.Name,
                    NormalizedEmail = registerRequest.Email.ToUpper(),
                    NormalizedUserName = registerRequest.Email.ToUpper()
                };

                var result = await _userManager.CreateAsync(user, registerRequest.Password);

                if (result.Succeeded)
                {
                    // Assign role based on IsAdmin flag
                    // Note: Public registration endpoint forces IsAdmin=false for security
                    // Only admins can promote users to Admin via the assign-role endpoint
                    var roleName = registerRequest.IsAdmin ? "Admin" : "Customer";

                    // Ensure role exists
                    if (!await _roleManager.RoleExistsAsync(roleName))
                    {
                        await _roleManager.CreateAsync(new IdentityRole(roleName));
                    }

                    // Assign role to user
                    await _userManager.AddToRoleAsync(user, roleName);

                    // Determine IsAdmin based on the ACTUAL role assigned, not the request
                    var isAdminRole = roleName == "Admin";

                    return new ResponseDTO
                    {
                        IsSuccess = true,
                        Message = $"User registered successfully as {roleName}.",
                        Result = new
                        {
                            User = new UserDTO
                            {
                                Id = user.Id,
                                Email = user.Email!,
                                Name = user.Name!
                            },
                            Role = roleName,
                            IsAdmin = isAdminRole  // Based on actual role assigned
                        }
                    };
                }
                else
                {
                    return new ResponseDTO
                    {
                        IsSuccess = false,
                        Message = string.Join(", ", result.Errors.Select(e => e.Description))
                    };
                }
            }
            catch (Exception ex)
            {
                return new ResponseDTO
                {
                    IsSuccess = false,
                    Message = $"Error occurred during registration: {ex.Message}"
                };
            }
        }

        public async Task<ResponseDTO> LoginAsync(LoginRequestDTO loginRequest)
        {
            try
            {
                var user = await _userManager.FindByEmailAsync(loginRequest.Email);

                if (user == null)
                {
                    return new ResponseDTO
                    {
                        IsSuccess = false,
                        Message = "Invalid email or password."
                    };
                }

                var isPasswordValid = await _userManager.CheckPasswordAsync(user, loginRequest.Password);

                if (!isPasswordValid)
                {
                    return new ResponseDTO
                    {
                        IsSuccess = false,
                        Message = "Invalid email or password."
                    };
                }

                // Get user roles
                var roles = await _userManager.GetRolesAsync(user);
                var isAdmin = roles.Contains("Admin");
                var roleName = isAdmin ? "Admin" : "Customer";

                // Generate JWT token
                var token = _jwtTokenGenerator.GenerateToken(user, roles);

                var loginResponse = new LoginResponseDTO
                {
                    User = new UserDTO
                    {
                        Id = user.Id,
                        Email = user.Email!,
                        Name = user.Name!
                    },
                    Token = token,
                    Role = roleName,
                    IsAdmin = isAdmin
                };

                return new ResponseDTO
                {
                    IsSuccess = true,
                    Message = "Login successful.",
                    Result = loginResponse
                };
            }
            catch (Exception ex)
            {
                return new ResponseDTO
                {
                    IsSuccess = false,
                    Message = $"Error occurred during login: {ex.Message}"
                };
            }
        }

        public async Task<ResponseDTO> AssignRoleAsync(string email, bool isAdmin)
        {
            try
            {
                var user = await _userManager.FindByEmailAsync(email);

                if (user == null)
                {
                    return new ResponseDTO
                    {
                        IsSuccess = false,
                        Message = "User not found."
                    };
                }

                // Remove all existing roles
                var currentRoles = await _userManager.GetRolesAsync(user);
                if (currentRoles.Any())
                {
                    await _userManager.RemoveFromRolesAsync(user, currentRoles);
                }

                // Assign new role based on boolean
                var roleName = isAdmin ? "Admin" : "Customer";
                var result = await _userManager.AddToRoleAsync(user, roleName);

                if (result.Succeeded)
                {
                    return new ResponseDTO
                    {
                        IsSuccess = true,
                        Message = $"User assigned as {roleName} successfully."
                    };
                }
                else
                {
                    return new ResponseDTO
                    {
                        IsSuccess = false,
                        Message = string.Join(", ", result.Errors.Select(e => e.Description))
                    };
                }
            }
            catch (Exception ex)
            {
                return new ResponseDTO
                {
                    IsSuccess = false,
                    Message = $"Error occurred while assigning role: {ex.Message}"
                };
            }
        }
    }
}
