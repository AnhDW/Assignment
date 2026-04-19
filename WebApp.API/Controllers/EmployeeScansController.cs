using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using OfficeOpenXml;
using System.Numerics;
using System.Threading.Tasks;
using WebApp.API.Dtos;
using WebApp.API.Entities;
using WebApp.API.Entities_HiPro;
using WebApp.API.Entities_HiTimeSheet;
using WebApp.API.Extensions;
using WebApp.API.Helpers;
using WebApp.API.Service_HiPro.IService_HiPro;
using WebApp.API.Service_HiTimeSheet.IService_HiTimeSheet;
using WebApp.API.Services.IServices;
using WebApp.API.Services_IT_VLH.IServices_IT_VLH;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace WebApp.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeScansController : ControllerBase
    {
        private readonly IEmployeeScanService _employeeScanService;
        private readonly IAssignmentService _assignmentService;
        private readonly ILineDiagramScheduleService _lineDiagramScheduleService;
        private readonly IUserService _userService;
        private readonly IIpLineService _ipLineService;
        private readonly IDmChuyenService _dmChuyenService;
        private readonly IHrPhongBanService _hrPhongBanService;
        private readonly IHrNhanVienService _hrNhanVienService;
        private readonly IHrNhanVienLichSuChuyenPhongService _hrNhanVienLichSuChuyenPhongService;
        private readonly ITheTuService _theTuService;

        private readonly IMapper _mapper;
        protected ResponseDto _responseDto;

        public EmployeeScansController(IEmployeeScanService employeeScanService, IMapper mapper, IUserService userService, IIpLineService ipLineService, IAssignmentService assignmentService, ILineDiagramScheduleService lineDiagramScheduleService, IDmChuyenService dmChuyenService, IHrPhongBanService hrPhongBanService, IHrNhanVienService hrNhanVienService, IHrNhanVienLichSuChuyenPhongService hrNhanVienLichSuChuyenPhongService, ITheTuService theTuService)
        {
            _employeeScanService = employeeScanService;
            _mapper = mapper;
            _responseDto = new ResponseDto();
            _userService = userService;
            _ipLineService = ipLineService;
            _assignmentService = assignmentService;
            _lineDiagramScheduleService = lineDiagramScheduleService;
            _dmChuyenService = dmChuyenService;
            _hrPhongBanService = hrPhongBanService;
            _hrNhanVienService = hrNhanVienService;
            _hrNhanVienLichSuChuyenPhongService = hrNhanVienLichSuChuyenPhongService;
            _theTuService = theTuService;
        }

        //[HttpGet]
        //public async Task<IActionResult> GetEmployeeScans([FromQuery] EmployeeScanParams employeeScanParams)
        //{
        //    var employeeScans = await _employeeScanService.GetEmployeeScans(employeeScanParams);

        //    Response.AddPaginationHeader(
        //        new PaginationHeader(employeeScans.CurrentPage, employeeScans.PageSize, employeeScans.TotalCount, employeeScans.TotalPages));

        //    foreach(var employee in employeeScans)
        //    {
        //        if(employee.CheckOut == DateTime.MinValue || employee.CheckOut == null)
        //        {
        //            employee.IsIn = true;
        //        }
        //    }
        //    _responseDto.Result = employeeScans;
        //    return Ok(_responseDto);
        //}

        [HttpGet]
        public async Task<IActionResult> GetEmployeeScans([FromQuery] EmployeeScanParams employeeScanParams)
        {
            var userCodesTask = GetUserCodes(employeeScanParams.LineCode ?? -1, employeeScanParams.Date);
            var userCodesByFromLineCodeTask = GetUserCodes(employeeScanParams.FromLineCode ?? -1, employeeScanParams.Date);

            await Task.WhenAll(userCodesTask, userCodesByFromLineCodeTask);
            var userCodes = userCodesTask.Result;
            var userCodesByFromLineCode = userCodesByFromLineCodeTask.Result;

            var employeeScans = await _employeeScanService.GetEmployeeScans(employeeScanParams, userCodes, userCodesByFromLineCode);

            Response.AddPaginationHeader(
                new PaginationHeader(employeeScans.CurrentPage, employeeScans.PageSize, employeeScans.TotalCount, employeeScans.TotalPages));

            var tasks = new List<Task>();
            foreach (var employeeScan in employeeScans)
            {
                tasks.Add(Task.Run(async () =>
                {
                    employeeScan.FromLineCode = await GetLineCode(employeeScan.UserCode, employeeScan.Date);
                    if (employeeScan.CheckOut == DateTime.MinValue || employeeScan.CheckOut == null)
                    {
                        employeeScan.IsIn = true;
                    }
                }));
            }
            await Task.WhenAll(tasks);
            _responseDto.Result = employeeScans;
            return Ok(_responseDto);
        }

        [HttpGet("get-all")]
        public async Task<IActionResult> GetAll([FromQuery] EmployeeScanParams employeeScanParams)
        {
            var userCodesTask = GetUserCodes(employeeScanParams.LineCode ?? -1, employeeScanParams.Date);
            var userCodesByFromLineCodeTask = GetUserCodes(employeeScanParams.FromLineCode ?? -1, employeeScanParams.Date);

            await Task.WhenAll(userCodesTask, userCodesByFromLineCodeTask);
            var userCodes = userCodesTask.Result;
            var userCodesByFromLineCode = userCodesByFromLineCodeTask.Result;

            var employeeScans = await _employeeScanService.GetEmployeeScans(employeeScanParams, userCodes, userCodesByFromLineCode);

            Response.AddPaginationHeader(
                new PaginationHeader(employeeScans.CurrentPage, employeeScans.PageSize, employeeScans.TotalCount, employeeScans.TotalPages));

            var tasks = new List<Task>();
            foreach (var employeeScan in employeeScans)
            {
                tasks.Add(Task.Run(async () =>
                {
                    employeeScan.FromLineCode = await GetLineCode(employeeScan.UserCode, employeeScan.Date);
                    if (employeeScan.CheckOut == DateTime.MinValue || employeeScan.CheckOut == null)
                    {
                        employeeScan.IsIn = true;
                    }
                }));
            }
            await Task.WhenAll(tasks);
            _responseDto.Result = employeeScans;
            return Ok(_responseDto);
        }

        [HttpGet("export-excel/{date}")]
        public async Task<IActionResult> ExportExcel(DateTime date)
        {
            var employeeScans = await _employeeScanService.GetEmployeeScansByDateAsync(date);
            var result = _mapper.Map<List<EmployeeScanDto>>(employeeScans);
            var task = new List<Task>();
            foreach (var employeeScan in result)
            {
                task.Add(Task.Run(async () =>
                {
                    employeeScan.User = _mapper.Map<UserDto>(await _userService.GetUserByCodeAsync(employeeScan.UserCode));
                    employeeScan.FromLineCode = await GetLineCode(employeeScan.UserCode, employeeScan.Date);
                    if (employeeScan.CheckOut == DateTime.MinValue || employeeScan.CheckOut == null)
                    {
                        employeeScan.IsIn = true;
                    }
                }));
            }
            await Task.WhenAll(task);
            _responseDto.Result = result;
            return Ok(_responseDto);
        }

        [HttpGet("check-is-scan/{userCode}/{lineCode}/{date}")]
        public async Task<IActionResult> CheckIsScan(string userCode, int lineCode, DateTime date)
        {
            bool isScan = true;
            
            var employeeScan = await _employeeScanService.GetMinCheckInByUserAndDate(userCode, lineCode, date);
            if (employeeScan == null)
            {
                isScan = false;
            }
            if (lineCode == (await GetLineCode(userCode, date)))
            {
                _responseDto.Result = new
                {
                    isScan,
                    sameLine = true,
                    checkIn = employeeScan != null ? employeeScan.CheckIn : null
                };
                return Ok(_responseDto);
            }

            _responseDto.Result = new
            {
                isScan,
                sameLine = false,
                checkIn = employeeScan != null ? employeeScan.CheckIn : null
            };
            return Ok(_responseDto);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(long id)
        {
            var employeeScan = await _employeeScanService.GetEmployeeScan(id);
            if (employeeScan == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Employee scan not found";
                return NotFound(_responseDto);
            }

            _responseDto.Result = employeeScan; 
            return Ok(_responseDto);
        }

        [HttpPost]
        public async Task<IActionResult> Scan([FromBody] EmployeeScanRequestDto model)
        {
            var user = await GetUserByQrCode(model.QRCode);
            var ipLine = await _ipLineService.GetIpLine(model.Ip);
            if (user == null || ipLine == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = user == null ? "Wrong card" : "The device IP has not been registered to any line";
                return NotFound(_responseDto);
            }
            bool isIn = await _employeeScanService.IsIn(user.Code);
            if (!(await _employeeScanService.CheckUserScanTime(user.Code!, isIn)))
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = isIn == true ? $"{user.Code} wait 2m" : $"{user.Code} wait 2m";
                return BadRequest(_responseDto);
            }
            var lastScan = await _employeeScanService.GetEmployeeScanByRecentTimes(user.Code!);
            if (!isIn)
            {
                if (lastScan != null && lastScan.CheckOut == null && lastScan.Date.Date == DateTime.Now.Date) 
                { 
                    _responseDto.IsSuccess = false; 
                    _responseDto.Message = $"Exit line {lastScan.LineCode}";
                    return BadRequest(_responseDto); 
                }
                if (ipLine.LineCode == await GetLineCode(user.Code, DateTime.Now.Date))
                {
                    _responseDto.IsSuccess = false;
                    _responseDto.Message = "You don't need to scan";
                    return BadRequest(_responseDto);
                }
                var employeeScan = new EmployeeScan
                {
                    UserCode = user!.Code!,
                    CheckIn = DateTime.Now,
                    CheckOut = null,
                    LineCode = ipLine.LineCode,
                    Date = DateTime.Now.Date
                };

                _employeeScanService.Add(employeeScan);
                _responseDto.Message = $"{user.Code} in";
            }
            else
            {
                bool isToday = DateTime.Now.Date == lastScan.Date.Date;
                if (lastScan.LineCode != ipLine.LineCode && isToday)
                {
                    _responseDto.IsSuccess = false;
                    _responseDto.Message = $"Exit line {lastScan.LineCode}";
                    return BadRequest(_responseDto);
                }

                _responseDto.Message = $"Reset status";
                if(isToday)
                {
                    lastScan.CheckOut = DateTime.Now;
                    _responseDto.Message = $"{user.Code} out";
                }

                _employeeScanService.Update(lastScan);
            }

            if(await _userService.SaveAllChange())
            {
                return Ok(_responseDto);
            }
            _responseDto.IsSuccess = false;
            _responseDto.Message = "Error while adding";
            return BadRequest(_responseDto);
        }

        [Authorize]
        [HttpPost("add")]
        public async Task<IActionResult> Add([FromBody] EmployeeScanDto model)
        {
            var currentUser = await _userService.GetUserById(User.GetUserId());
            if (!currentUser.IsEditEmployeeScan)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Không có quyền cập nhật";
                return BadRequest(_responseDto);
            }
            var user = await _userService.GetUserByCode(model.UserCode);
            var line = await _dmChuyenService.GetChuyenByCode(model.LineCode);
            if (line == null || user == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Not found";
                return NotFound(_responseDto);
            }
            if (model.LineCode == await GetLineCode(user.Code, model.Date))
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "You don't need to scan";
                return BadRequest(_responseDto);
            }
            _employeeScanService.Add(_mapper.Map<EmployeeScan>(model));
            if (await _userService.SaveAllChange())
            {
                _responseDto.Message = "Thêm thành công";
                return Ok(_responseDto);
            }
            _responseDto.IsSuccess = false;
            _responseDto.Message = "Lỗi trong quá trình thêm";
            return BadRequest(_responseDto);
        }

        [Authorize]
        [HttpPut("update")]
        public async Task<IActionResult> Update([FromBody] EmployeeScanDto model)
        {
            var currentUser = await _userService.GetUserById(User.GetUserId());
            if (!currentUser.IsEditEmployeeScan)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Không có quyền cập nhật";
                return BadRequest(_responseDto);
            }
            var employeeScan = await _employeeScanService.GetEmployeeScan(model.Id);
            if (employeeScan == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Not found";
                return NotFound(_responseDto);
            }
            var user = await _userService.GetUserByCode(model.UserCode);
            var line = await _dmChuyenService.GetChuyenByCode(model.LineCode);
            if (line == null || user == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Not found";
                return NotFound(_responseDto);
            }
            
            employeeScan.CheckIn = model.CheckIn;
            employeeScan.CheckOut = model.CheckOut;
            if (employeeScan.CheckOut == null || employeeScan.CheckOut == DateTime.MinValue)
            {
                user.IsIn = true;
            }
            else
            {
                user.IsIn = false;
            }

            _employeeScanService.Update(employeeScan);
            _userService.Update(user);    
            if (await _userService.SaveAllChange())
            {
                _responseDto.Message = "Cập nhật thành công";
                return Ok(_responseDto);
            }
            _responseDto.IsSuccess = false;
            _responseDto.Message = "Lỗi trong quá trình cập nhật";
            return BadRequest(_responseDto);
        }

        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> Delete(long id)
        {
            var employeeScan = await _employeeScanService.GetEmployeeScan(id);
            if (employeeScan == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Not found";
                return NotFound(_responseDto);
            }
            _employeeScanService.Delete(employeeScan);
            if (await _userService.SaveAllChange())
            {
                _responseDto.Message = "Xóa thành công";
                return Ok(_responseDto);
            }
            _responseDto.IsSuccess = false;
            _responseDto.Message = "Lỗi trong quá trình xóa";
            return BadRequest(_responseDto);
        }

        [HttpPut("update-all-assignment/{date}")]
        public async Task<IActionResult> UpdateAllAssignment(DateTime date)
        {
            var assignments = await _assignmentService.GetAssignmentsByDate(date);
            assignments = assignments.Where(x => x.ThuocChuyen != x.MaChuyen && x.MaChuyen == 25).ToList();
            var employeeScans = await _employeeScanService.GetEmployeeScansByDateAsync(date);
            foreach (var assignment in assignments)
            {
                var esByLineAndUser = employeeScans.Where(x => x.LineCode == assignment.MaChuyen && x.UserCode == assignment.SoThe).ToList();
                if (esByLineAndUser.Any())
                {
                    assignment.StartTime = esByLineAndUser.Min(x => (x.CheckIn ?? DateTime.Now));
                    assignment.EndTime = esByLineAndUser.Max(x => (x.CheckOut ?? DateTime.MinValue));
                    _assignmentService.Update(assignment);
                }
            }
            if (await _userService.SaveAllChange())
            {
                _responseDto.Message = "Thành công";
                return Ok(_responseDto);
            }
            _responseDto.IsSuccess = false;
            _responseDto.Message = "Không có người hỗ trợ hôm nay";
            return BadRequest(_responseDto);
        }

        //[HttpPut]
        //public async Task<IActionResult> Update()
        //{
        //    var employeeScans = await _employeeScanService.GetEmployeeScans();

        //    foreach (var employee in employeeScans)
        //    {
        //        employee.Date = employee.CheckIn.Date;
        //    }

        //    if (await _userService.SaveAllChange())
        //    {
        //        _responseDto.Message = "Thành công";
        //        return Ok(_responseDto);
        //    }

        //    return BadRequest(_responseDto);
        //}

        [HttpPut("set-is-edit-employee-scan")]
        public async Task<IActionResult> SetIsEditEmployeeScan([FromBody] List<string> userCodes)
        {
            var users = await _userService.GetApplicationUsersByCodes(userCodes);
            foreach (var user in users)
            {
                user.IsEditEmployeeScan = true;
                _userService.Update(user);
            }

            if (await _userService.SaveAllChange())
            {
                _responseDto.Message = "Cập nhật thành công";
                return Ok(_responseDto);
            }
            _responseDto.IsSuccess = false;
            _responseDto.Message = "Lỗi trong quá trình cập nhật";
            return BadRequest(_responseDto);
        }

        [HttpPut("import-excel")]
        public async Task<IActionResult> ImportExcel([FromForm] ImportEmployeeScansDto importEmployeeScansDto)
        {
            if (importEmployeeScansDto.ScanFile == null || importEmployeeScansDto.ScanFile.Length == 0)
                return BadRequest("File not selected");

            List<EmployeeScan> employeeScan = new List<EmployeeScan>();

            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
            using (var stream = new MemoryStream())
            {
                await importEmployeeScansDto.ScanFile.CopyToAsync(stream);
                using (var package = new ExcelPackage(stream))
                {
                    ExcelWorksheet worksheet = package.Workbook.Worksheets[0];
                    int rowCount = worksheet.Dimension.Rows;
                    int colCount = worksheet.Dimension.Columns;
                    for (int row = 2; row <= rowCount; row++)
                    {
                        string code = worksheet.Cells[row, 1].Text.Trim();
                        int toLineCode = int.Parse(worksheet.Cells[row, 2].Text.Trim());
                        TimeOnly startTimeStr = TimeOnly.Parse(worksheet.Cells[row, 3].Text.Trim());
                        TimeOnly endTimeStr = TimeOnly.Parse(worksheet.Cells[row, 4].Text.Trim());
                        DateTime startTime = importEmployeeScansDto.ScanDate.Date.Add(startTimeStr.ToTimeSpan());
                        DateTime endTime = importEmployeeScansDto.ScanDate.Date.Add(endTimeStr.ToTimeSpan());
                        employeeScan.Add(new EmployeeScan
                        {
                            UserCode = code,
                            LineCode = toLineCode,
                            CheckIn = startTime,
                            CheckOut = endTime,
                            Date = importEmployeeScansDto.ScanDate.Date
                        });
                    }
                }
            }

            var userCodes = employeeScan.Select(x => x.UserCode).Distinct().ToList();
            var deleteEmployeeScans = await _employeeScanService.GetEmployeeScanByUserCodesAndDate(userCodes, importEmployeeScansDto.ScanDate.Date);
            _employeeScanService.DeleteRange(deleteEmployeeScans);
            _employeeScanService.AddRange(employeeScan);

            if (await _userService.SaveAllChange())
            {
                _responseDto.Message = "Import successful";
                return Ok(_responseDto);
            }

            _responseDto.Result = employeeScan;
            return Ok(_responseDto);
        }

        private async Task<ApplicationUser> GetUserByQrCode(string qrCode)
        {
            var userCode = await _theTuService.GetMaNVByMaTheTu(qrCode);
            var user = await _userService.GetUserByCode(userCode);
            if(user == null)
            {
                user = await _userService.GetUserByQrCode(qrCode);
            }
            return user;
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
                //return await GetLineCode(userCode);
                return -100;
            }
            else if (department.MaChuyen == null)
            {
                return -100;
            }
            else return int.Parse(department.MaChuyen);
        }

        private async Task<List<string>> GetUserCodes(int lineCode, DateTime date)
        {
            var department = await _hrPhongBanService.GetHrPhongBanByLineCodeAsync(lineCode);
            if (department == null) return new List<string>();

            var userCodes = await _hrNhanVienLichSuChuyenPhongService.GetUserCodeByDepartmentAndDateAsync(department.Id, date);
            return userCodes;
        }
    }
}
