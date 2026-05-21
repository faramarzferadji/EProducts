using Microsoft.AspNetCore.Identity;
using MyScalar1.Auth.Data;
using MyScalar1.Auth.Models;
using MyScalar1.Auth.Service.IService;

namespace MyScalar1.Auth.Service
{
    public class AuthService : IAuthService
    {
        private readonly AppDbContext _db;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public AuthService(AppDbContext db, UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            _db = db;
            _userManager = userManager;
            _roleManager = roleManager;
        }

        public async Task<ResponseDTO> RegisterAsync(RegisterRequestDTO model)
        {
            var response = new ResponseDTO();

            try
            {
                // Check if user already exists
                var existingUser = await _userManager.FindByEmailAsync(model.Email);
                if (existingUser != null)
                {
                    response.IsSuccess = false;
                    response.Message = "User already exists with this email";
                    return response;
                }

                // Create new user
                var user = new ApplicationUser
                {
                    UserName = model.Email,
                    Email = model.Email,
                    Name = model.Name,
                    EmailConfirmed = true
                };

                var result = await _userManager.CreateAsync(user, model.Password);

                if (result.Succeeded)
                {
                    // Assign role based on IsAdmin flag
                    var roleName = model.IsAdmin ? "Admin" : "Customer";

                    // Ensure role exists
                    if (!await _roleManager.RoleExistsAsync(roleName))
                    {
                        await _roleManager.CreateAsync(new IdentityRole(roleName));
                    }

                    await _userManager.AddToRoleAsync(user, roleName);

                    response.Message = "User registered successfully";
                    response.Result = new UserDTO
                    {
                        Id = user.Id,
                        Email = user.Email,
                        Name = user.Name
                    };
                }
                else
                {
                    response.IsSuccess = false;
                    response.Message = string.Join(", ", result.Errors.Select(e => e.Description));
                }
            }
            catch (Exception ex)
            {
                response.IsSuccess = false;
                response.Message = $"Error: {ex.Message}";
            }

            return response;
        }

        public async Task<ResponseDTO> AssignRoleAsync(string email, bool isAdmin)
        {
            var response = new ResponseDTO();

            try
            {
                var user = await _userManager.FindByEmailAsync(email);
                if (user == null)
                {
                    response.IsSuccess = false;
                    response.Message = "User not found";
                    return response;
                }

                var roleName = isAdmin ? "Admin" : "Customer";

                // Remove all existing roles
                var currentRoles = await _userManager.GetRolesAsync(user);
                if (currentRoles.Any())
                {
                    await _userManager.RemoveFromRolesAsync(user, currentRoles);
                }

                // Assign new role
                await _userManager.AddToRoleAsync(user, roleName);

                response.Message = $"Role '{roleName}' assigned successfully to {email}";
            }
            catch (Exception ex)
            {
                response.IsSuccess = false;
                response.Message = $"Error: {ex.Message}";
            }

            return response;
        }
    }
}
