using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using WebApp.API.Dtos;
using WebApp.API.Dtos_HiPro;
using WebApp.API.Entities;
using WebApp.API.Entities_HiPro;
using WebApp.API.Extensions;
using WebApp.API.Service_HiPro.IService_HiPro;
using WebApp.API.Service_HiTimeSheet.IService_HiTimeSheet;
using WebApp.API.Services.IServices;

namespace WebApp.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly IUserService _userService;
        private readonly IHrNhanVienService _hrNhanVienService;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IFileService _fileService;
        private readonly IDmLaoDongService _dmLaoDongService;
        protected ResponseDto _response;

        public AuthController(IAuthService authService, IUserService userService, IFileService fileService, IDmLaoDongService dmLaoDongService, UserManager<ApplicationUser> userManager, IHrNhanVienService hrNhanVienService)
        {
            _authService = authService;
            _response = new ResponseDto();
            _userService = userService;
            _fileService = fileService;
            _dmLaoDongService = dmLaoDongService;
            _userManager = userManager;
            _hrNhanVienService = hrNhanVienService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromForm] RegistrationRequestDto model)
        {
            if (model.file != null)
            {
                model.AvatarUrl = _fileService.AddAttachment(model.file);
            }

            var errorMessage = await _authService.Register(model);

            if (!string.IsNullOrEmpty(errorMessage))
            {
                _response.IsSuccess = false;
                _response.Message = errorMessage;
                return BadRequest(_response);
            }
            _response.Message = "Registration Success";
            return Ok(_response);
        }

        [HttpPost("auto-register-hl")]
        public async Task<IActionResult> RegisterAll()
        {
            var dmLaoDongsTask = _dmLaoDongService.GetUsersAsync();
            var usersTask = _userService.GetUsersAsync();
            await Task.WhenAll(dmLaoDongsTask, usersTask);

            var dmLaoDongs = dmLaoDongsTask.Result;
            var users = usersTask.Result;

            var existsCodes = users.Select(x => x.Code).Distinct().ToList();
            dmLaoDongs = dmLaoDongs.Where(x => !existsCodes.Contains(x.SoThe!) && x.SoThe != null).ToList();

            foreach (var item in dmLaoDongs)
            {
                var registrationTask = await _authService.Register(new RegistrationRequestDto
                {
                    Email = item.SoThe + "@gmail.com",
                    Code = item.SoThe,
                    FullName = item.HoTen,
                    AvatarUrl = $"http://113.161.232.169:8886/mmimages/laodong/{item.SoThe}.jpg",
                    Password = "Pa$$w0rd",
                    ConfirmPassword = "Pa$$w0rd"
                });
            }

            _response.Result = dmLaoDongs;
            _response.Message = "Registration Success";
            return Ok(_response);
        }

        [HttpPost("auto-register-hts")]
        public async Task<IActionResult> RegisterAllHts()
        {
            var hrNhanViensTask = _hrNhanVienService.GetUsersAsync();
            var usersTask = _userService.GetUsersAsync();
            await Task.WhenAll(hrNhanViensTask, usersTask);

            var hrNhanViens = hrNhanViensTask.Result;
            var users = usersTask.Result;

            var existsCodes = users.Select(x => x.Code).Distinct().ToList();
            hrNhanViens = hrNhanViens.Where(x => !existsCodes.Contains(x.SoThe!)).ToList();

            foreach (var item in hrNhanViens)
            {
                var registrationTask = await _authService.Register(new RegistrationRequestDto
                {
                    Email = item.SoThe + "@gmail.com",
                    Code = item.SoThe,
                    FullName = item.HoTen,
                    AvatarUrl = $"http://113.161.232.169:8886/mmimages/laodong/{item.SoThe}.jpg",
                    Password = "Pa$$w0rd",
                    ConfirmPassword = "Pa$$w0rd"
                });
            }

            _response.Result = hrNhanViens;
            _response.Message = $"Registration Success {hrNhanViens.Count} users";
            return Ok(_response);
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequestDto model)
        {
            var loginResponse = await _authService.Login(model);
            if (loginResponse.User == null)
            {
                _response.IsSuccess = false;
                _response.Message = "Username or password incorrect";
                return BadRequest(_response);
            }
            _response.Result = loginResponse;
            return Ok(_response);
        }

        [HttpPost("QR-login")]
        public async Task<IActionResult> QRLogin([FromBody] QRLoginRequestDto model)
        {
            var loginResponse = await _authService.QRLogin(model);
            if (loginResponse.User == null)
            {
                _response.IsSuccess = false;
                _response.Message = "Username or password incorrect";
                return BadRequest(_response);
            }

            _response.Result = loginResponse;
            return Ok(_response);
        }


        [HttpPost("assign-role")]
        public async Task<IActionResult> AssignRole([FromBody] AssignRoleRequestDto model)
        {
            var assignRoleSuccessful = await _authService.AssignRole(model.Email, model.RoleName!.ToUpper());
            if (!assignRoleSuccessful)
            {
                _response.IsSuccess = false;
                _response.Message = "Error encountered";
                return BadRequest(_response);
            }

            return Ok(_response);
        }

        [HttpPost("assign-role-leader")]
        public async Task<IActionResult> AssignRoleAll([FromBody] List<string> userCodes)
        {
            List<string> codes = new List<string>();
            var roleNames = new List<string>()
            {
                "Admin", "Leader", "SCAN_MANAGEMENT", "LOCK_ASSIGNMENT"
            };
            foreach (var userCode in userCodes)
            {
                foreach (var roleName in roleNames)
                {
                    var assignRoleSuccessful = await _authService.AssignRole($"{userCode}@gmail.com", roleName.ToUpper());
                    if (!assignRoleSuccessful)
                    {
                        codes.Add(userCode);
                    }
                }
            }

            if (codes.Count > 0)
            {
                _response.IsSuccess = false;
                _response.Result = codes;
                _response.Message = "Một vài thẻ chưa được đăng ký tài khoản";
                return BadRequest(_response);
            }

            _response.Message = "Phân quyền thành công";
            return Ok(_response);
        }

        [HttpPost("assign-role-additional-output")]
        public async Task<IActionResult> AssignRoleAdditionalOutput([FromBody] List<string> userCodes)
        {
            List<string> codes = new List<string>();
            var roleNames = new List<string>()
            {
                "EDIT_ADDITIONAL_OUTPUT"
            };
            foreach (var userCode in userCodes)
            {
                foreach (var roleName in roleNames)
                {
                    var assignRoleSuccessful = await _authService.AssignRole($"{userCode}@gmail.com", roleName.ToUpper());
                    if (!assignRoleSuccessful)
                    {
                        codes.Add(userCode);
                    }
                }
            }

            if (codes.Count > 0)
            {
                _response.IsSuccess = false;
                _response.Result = codes;
                _response.Message = "Một vài thẻ chưa được đăng ký tài khoản";
                return BadRequest(_response);
            }

            _response.Message = "Phân quyền thành công";
            return Ok(_response);
        }

        [Authorize]
        [HttpPost("change-password")]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordDto changePasswordDto)
        {
            var currentUser = await _userService.GetUserById(User.GetUserId());
            if (currentUser == null)
            {
                _response.IsSuccess = false;
                _response.Message = "User not found";
            }
            if (!await _authService.CheckPassword(currentUser!, changePasswordDto.CurrentPassword))
            {
                _response.IsSuccess = false;
                _response.Message = "Password incorrect";
                return BadRequest(_response);
            }

            if (await _authService.ChangePassword(currentUser!, changePasswordDto))
            {
                _response.IsSuccess = true;
                _response.Message = "Change successfully";
                return Ok(_response);
            }

            _response.IsSuccess = false;
            _response.Message = "Error during change";
            return BadRequest(_response);
        }

        [HttpPost("reset-password/{code}")]
        public async Task<IActionResult> ResetPassword(string code)
        {
            var user = await _userService.GetUserByCode(code);
            if (user == null)
            {
                _response.IsSuccess = false;
                _response.Message = "User not exists";
                return NotFound(_response);
            }

            var resetToken = await _userManager.GeneratePasswordResetTokenAsync(user);
            var resetResult = await _userManager.ResetPasswordAsync(user, resetToken, "Pa$$w0rd");

            if(resetResult.Succeeded)
            {
                _response.Message = "Password reset successfully";
                return Ok(_response);
            }

            _response.IsSuccess = false;
            _response.Message = "Error when reset password";
            return BadRequest(_response);
        }

    }
}
