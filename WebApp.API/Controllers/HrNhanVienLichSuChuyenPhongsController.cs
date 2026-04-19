using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebApp.API.Dtos;
using WebApp.API.Entities;
using WebApp.API.Service_HiTimeSheet;
using WebApp.API.Service_HiTimeSheet.IService_HiTimeSheet;
using WebApp.API.Services.IServices;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace WebApp.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HrNhanVienLichSuChuyenPhongsController : ControllerBase
    {
        private readonly IHrNhanVienLichSuChuyenPhongService _hrNhanVienLichSuChuyenPhongService;
        private readonly IHrNhanVienChamCongHangNgayService _hrNhanVienChamCongHangNgayService;
        private readonly IHrNhanVienService _hrNhanVienService;
        private readonly IEmployeeScanService _employeeScanService;
        private readonly IHrPhongBanService _hrPhongBanService;
        private readonly IUserService _userService;
        protected ResponseDto _responseDto;

        public HrNhanVienLichSuChuyenPhongsController(IHrNhanVienLichSuChuyenPhongService hrNhanVienLichSuChuyenPhongService, IHrPhongBanService hrPhongBanService, IUserService userService, IEmployeeScanService employeeScanService, IHrNhanVienService hrNhanVienService, IHrNhanVienChamCongHangNgayService hrNhanVienChamCongHangNgayService)
        {
            _hrNhanVienLichSuChuyenPhongService = hrNhanVienLichSuChuyenPhongService;
            _responseDto = new ResponseDto();
            _hrPhongBanService = hrPhongBanService;
            _userService = userService;
            _employeeScanService = employeeScanService;
            _hrNhanVienService = hrNhanVienService;
            _hrNhanVienChamCongHangNgayService = hrNhanVienChamCongHangNgayService;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            _responseDto.Result = await _hrNhanVienLichSuChuyenPhongService.GetAll();
            return Ok(_responseDto);
        }

        [HttpGet("{lineCode}/{date}")]
        public async Task<IActionResult> GetByLineCodeAndDate(int lineCode, DateTime date)
        {
            var phongBan = await _hrPhongBanService.GetHrPhongBanByLineCode(lineCode);
            var userCodes = await _hrNhanVienLichSuChuyenPhongService.GetUserCodeByDepartmentAndDateAsync(phongBan.Id, date);
            var users = await _userService.GetApplicationUsersByCodes(userCodes);
            _responseDto.Result = users;
            return Ok(_responseDto);
        }

        [HttpGet("list-of-users-by-time/{lineCode}/{dateTime}")]
        public async Task<IActionResult> ListOfUsersByTime(int lineCode, DateTime dateTime)
        {
            var phongBan = await _hrPhongBanService.GetHrPhongBanByLineCode(lineCode);
            var userCodes = await _hrNhanVienLichSuChuyenPhongService.GetUserCodeByDepartmentAndDateAsync(phongBan.Id, dateTime.Date);
            var addUserCodes = await _employeeScanService.GetEmployeeScansJoinTheLineAsync(lineCode, dateTime);
            var delUserCodes = await _employeeScanService.GetEmployeeScansLeaveTheLineAsync(userCodes, dateTime);
            userCodes.AddRange(addUserCodes.Select(x=>x.UserCode));
            foreach (var userCode in delUserCodes.Select(x=>x.UserCode))
            {
                userCodes.Remove(userCode);
            }
            var users = await _userService.GetApplicationUsersByCodes(userCodes);

            var result = await Task.WhenAll(
                users.Select(async x => {
                    var chamCong = await _hrNhanVienChamCongHangNgayService.GetAsync(x.Code, DateOnly.FromDateTime(dateTime));
                    var employeeScan = addUserCodes.FirstOrDefault(es=>es.UserCode==x.Code);
                    return new
                    {
                        x.Code,
                        tuChuyen = await GetLineCode(x.Code, dateTime.Date),
                        denChuyen = lineCode,
                        leaveCode = chamCong?.LeaveCode, // Nếu chamCong là null thì leaveCode cũng sẽ null
                        dateTime,
                        startTime = employeeScan != null ? TimeOnly.FromDateTime(employeeScan.CheckIn ?? DateTime.Now) : new TimeOnly(7, 30, 00),
                    };
                })
            );

            _responseDto.Result = result;
            return Ok(_responseDto);
        }

        private async Task<int> GetLineCode(string userCode)
        {
            var departmentId = await _hrNhanVienService.GetPhongBanByUserCodeAsync(userCode);
            var department = await _hrPhongBanService.GetHrPhongBanByIdAsync(departmentId);
            int line;
            if (department == null)
            {
                line = -100;
            }
            else if (department.MaChuyen == null)
            {
                line = -100;
            }
            else
            {
                line = int.Parse(department.MaChuyen!);
            }
            return line;
        }

        private async Task<int> GetLineCode(string userCode, DateTime date)
        {
            var departmentId = await _hrNhanVienLichSuChuyenPhongService.GetDepartmentIdByUserCodeAndDateAsync(userCode, date);
            var department = await _hrPhongBanService.GetHrPhongBanByIdAsync(departmentId);
            if (department == null)
            {
                return await GetLineCode(userCode);
            }
            else if (department.MaChuyen == null)
            {
                return -100;
            }
            else return int.Parse(department.MaChuyen);
        }
    }
}
