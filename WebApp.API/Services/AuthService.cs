using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using WebApp.API.Data;
using WebApp.API.Dtos;
using WebApp.API.Entities;
using WebApp.API.Services.IServices;

namespace WebApp.API.Services
{
    public class AuthService : IAuthService
    {
        private readonly AppDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly IJwtTokenGenerator _jwtTokenGenerator;
        private readonly IMapper _mapper;

        public AuthService(AppDbContext context, UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager, IJwtTokenGenerator jwtTokenGenerator, IMapper mapper)
        {
            _context = context;
            _userManager = userManager;
            _roleManager = roleManager;
            _jwtTokenGenerator = jwtTokenGenerator;
            _mapper = mapper;
        }

        public async Task<bool> AssignRole(string email, string roleName)
        {
            var user = _context.ApplicationUsers.FirstOrDefault(u => u.Email!.ToLower() == email.ToLower() ||u.Code == email);
            if (user != null)
            {
                if (!_roleManager.RoleExistsAsync(roleName).GetAwaiter().GetResult())
                {
                    _roleManager.CreateAsync(new IdentityRole(roleName)).GetAwaiter().GetResult();
                }
                await _userManager.AddToRoleAsync(user, roleName);
                return true;
            }

            return false;
        }

        public async Task<bool> ChangePassword(ApplicationUser user, ChangePasswordDto changePasswordDto)
        {

            var change = await _userManager.ChangePasswordAsync(
                user, 
                changePasswordDto.CurrentPassword, 
                changePasswordDto.NewPassword);
            return change.Succeeded;
        }

        public async Task<bool> CheckPassword(ApplicationUser user, string currentPassword)
        {
            return await _userManager.CheckPasswordAsync(user, currentPassword);
        }

        public async Task<bool> CheckUserRole(ApplicationUser user, string roleName)
        {
            var isInRole = await _userManager.IsInRoleAsync(user, roleName);
         
            if (isInRole)
                return true;
            else
                return false;
        }

        public async Task<LoginResponseDto> Login(LoginRequestDto loginRequestDto)
        {
            var user = _context
                .ApplicationUsers
                .FirstOrDefault(u => u.UserName!.ToLower() == loginRequestDto.UserName.ToLower()
                || u.Code == loginRequestDto.UserName);

            bool isValid = await _userManager.CheckPasswordAsync(user!, loginRequestDto.Password);
            if (!isValid)
            {
                return new LoginResponseDto();
            }

            var roles = await _userManager.GetRolesAsync(user!);
            var token = _jwtTokenGenerator.GenerateToken(user!, roles);

            UserDto userDto = new()
            {
                Id = user!.Id,
                Email = user.Email!,
                Code = user.Code!,
                FullName = user.FullName,
                PhoneNumber = user.PhoneNumber!,
                AvatarUrl = user.AvatarUrl,
                Roles = roles,
                LockLeaveCode = user.LockLeaveCode
            };

            LoginResponseDto loginResponseDto = new()
            {
                User = userDto,
                Token = token
            };

            return loginResponseDto;
        }
        public async Task<LoginResponseDto> QRLogin(QRLoginRequestDto qrLoginRequestDto)
        {
            var user = _context
                .ApplicationUsers
                .FirstOrDefault(u=>u.QRCode == qrLoginRequestDto.QRCode);

            var roles = await _userManager.GetRolesAsync(user!);
            var token = _jwtTokenGenerator.GenerateToken(user!, roles);

            UserDto userDto = new()
            {
                Id = user!.Id,
                Email = user.Email!,
                Code = user.Code!,
                FullName = user.FullName,
                PhoneNumber = user.PhoneNumber!,
                AvatarUrl = user.AvatarUrl,
                Roles = roles
            };

            LoginResponseDto loginResponseDto = new()
            {
                User = userDto,
                Token = token
            };

            return loginResponseDto;
        }

        public async Task<string> Register(RegistrationRequestDto registrationRequestDto)
        {
            ApplicationUser user = new()
            {
                UserName = registrationRequestDto.Email,
                Email = registrationRequestDto.Email,
                NormalizedEmail = registrationRequestDto.Email!.ToUpper(),
                Code = registrationRequestDto.Code!,
                FullName = registrationRequestDto.FullName!,
                PhoneNumber = registrationRequestDto.PhoneNumber,
                EmailConfirmed = true,
                AvatarUrl = registrationRequestDto.AvatarUrl
            };

            try
            {
                var result = await _userManager.CreateAsync(user, registrationRequestDto.Password!);
                if (result.Succeeded)
                {
                    var userToReturn = _context.ApplicationUsers.First(u => u.UserName == registrationRequestDto.Email);

                    UserDto userDto = new()
                    {
                        Id = userToReturn.Id,
                        Email = registrationRequestDto.Email,
                        Code = registrationRequestDto.Code!,
                        FullName = registrationRequestDto.FullName!,
                        PhoneNumber = registrationRequestDto.PhoneNumber!,
                        AvatarUrl = registrationRequestDto.AvatarUrl
                    };

                    return "";
                }
                else
                {
                    return result.Errors.FirstOrDefault()!.Description;
                }
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }
    }
}
