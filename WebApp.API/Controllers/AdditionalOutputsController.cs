using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;
using WebApp.API.Dtos;
using WebApp.API.Entities;
using WebApp.API.Entities_eGMF;
using WebApp.API.Entities_HiPro;
using WebApp.API.Entities_HiTimeSheet;
using WebApp.API.Extensions;
using WebApp.API.Helpers;
using WebApp.API.Service_HiPro;
using WebApp.API.Service_HiPro.IService_HiPro;
using WebApp.API.Service_HiTimeSheet;
using WebApp.API.Service_HiTimeSheet.IService_HiTimeSheet;
using WebApp.API.Services.IServices;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace WebApp.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AdditionalOutputsController : ControllerBase
    {
        private readonly IHrNhanVienLichSuChuyenPhongService _hrNhanVienLichSuChuyenPhongService;
        private readonly IHrNhanVienLichSuChuyenPhongViTriService _hrNhanVienLichSuChuyenPhongViTriService;
        private readonly IHrNhanVienChamCongHangNgayService _hrNhanVienChamCongHangNgayService;
        private readonly INvQuiTrinhCongNgheService _nvQuiTrinhCongNgheService;
        private readonly INvSoDoChuyenService _nvSoDoChuyenService;
        private readonly INvSoDoChuyenTramCongDoanService _nvSoDoChuyenTramCongDoanService;
        private readonly IAdditionalOutputService _additionalOutputService;
        private readonly IAssignmentService _assignmentService;
        private readonly IAuthService _authService;
        private readonly IUserService _userService;
        private readonly IHrLyDoVangService _hrLyDoVangService;
        private readonly IHrPhongBanService _hrPhongBanService;
        private readonly IHrNhanVienService _hrNhanVienService;
        private readonly IEmployeeScanService _employeeScanService;
        private readonly ILockService _lockService;
        private readonly IDmSanPhamService _dmSanPhamService;
        private readonly EGmfContext _eGmfContext;
        private readonly IDmChuyenService _chuyenService;
        private readonly INvSoDoChuyenTramService _nvSoDoChuyenTramService;
        private readonly INvQuiTrinhCongNgheChiTietService _nvQuiTrinhCongNgheChiTietService;
        private readonly IDmCongDoanChuanService _dmCongDoanChuanService;
        private readonly IMapper _mapper;
        protected ResponseDto _responseDto;

        public AdditionalOutputsController(IAdditionalOutputService additionalOutputService, IAssignmentService assignmentService, IUserService userService, IMapper mapper, IAuthService authService, IHrLyDoVangService hrLyDoVangService, IHrPhongBanService hrPhongBanService, IHrNhanVienService hrNhanVienService, ILockService lockService, IEmployeeScanService employeeScanService, IHrNhanVienLichSuChuyenPhongService hrNhanVienLichSuChuyenPhongService, IDmSanPhamService dmSanPhamService, EGmfContext eGmfContext, IDmChuyenService chuyenService, IHrNhanVienChamCongHangNgayService hrNhanVienChamCongHangNgayService, IHrNhanVienLichSuChuyenPhongViTriService hrNhanVienLichSuChuyenPhongViTriService, INvQuiTrinhCongNgheService nvQuiTrinhCongNgheService, INvSoDoChuyenService nvSoDoChuyenService, INvSoDoChuyenTramCongDoanService nvSoDoChuyenTramCongDoanService, INvSoDoChuyenTramService nvSoDoChuyenTramService, INvQuiTrinhCongNgheChiTietService nvQuiTrinhCongNgheChiTietService, IDmCongDoanChuanService dmCongDoanChuanService)
        {
            _additionalOutputService = additionalOutputService;
            _assignmentService = assignmentService;
            _userService = userService;
            _mapper = mapper;
            _responseDto = new ResponseDto();
            _authService = authService;
            _hrLyDoVangService = hrLyDoVangService;
            _hrPhongBanService = hrPhongBanService;
            _hrNhanVienService = hrNhanVienService;
            _lockService = lockService;
            _employeeScanService = employeeScanService;
            _hrNhanVienLichSuChuyenPhongService = hrNhanVienLichSuChuyenPhongService;
            _dmSanPhamService = dmSanPhamService;
            _eGmfContext = eGmfContext;
            _chuyenService = chuyenService;
            _hrNhanVienChamCongHangNgayService = hrNhanVienChamCongHangNgayService;
            _hrNhanVienLichSuChuyenPhongViTriService = hrNhanVienLichSuChuyenPhongViTriService;
            _nvQuiTrinhCongNgheService = nvQuiTrinhCongNgheService;
            _nvSoDoChuyenService = nvSoDoChuyenService;
            _nvSoDoChuyenTramCongDoanService = nvSoDoChuyenTramCongDoanService;
            _nvSoDoChuyenTramService = nvSoDoChuyenTramService;
            _nvQuiTrinhCongNgheChiTietService = nvQuiTrinhCongNgheChiTietService;
            _dmCongDoanChuanService = dmCongDoanChuanService;
        }

        [HttpGet("{productCode}/{lineCode}/{date}")]
        public async Task<IActionResult> Get(string productCode, int lineCode, DateTime date)
        {
            var additionalOutput = await _additionalOutputService.GetAdditionalOutput(productCode, lineCode, date.Date);
            if (additionalOutput == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Not found";
                return NotFound(_responseDto);
            }
            _responseDto.Result = additionalOutput;
            return Ok(_responseDto);
        }
        [HttpGet]
        public async Task<IActionResult> Get([FromQuery] ProductivityParams productivityParams)
        {
            var additionalOutput = await _additionalOutputService.GetAdditionalOutput(productivityParams.ProductCode, productivityParams.LineCode, productivityParams.DateTime);
            if (additionalOutput == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Not found";
                return NotFound(_responseDto);
            }
            _responseDto.Result = additionalOutput;
            return Ok(_responseDto);
        }
        
        [HttpGet("leave-lock/{productCode}/{lineCode}/{date}")]
        public async Task<IActionResult> GetLeaveLock(string productCode, int lineCode, DateTime date)
        {
            _responseDto.Result = await _additionalOutputService.CheckLeaveLock(productCode, lineCode, date);
            return Ok(_responseDto);
        }

        [HttpGet("leave-lock")]
        public async Task<IActionResult> GetLeaveLock2([FromQuery] ProductivityParams productivityParams)
        {
            _responseDto.Result = await _additionalOutputService.CheckLeaveLock(productivityParams.ProductCode, productivityParams.LineCode, productivityParams.DateTime);
            return Ok(_responseDto);
        }

        [Authorize]
        [HttpPut("leave-lock/{productCode}/{lineCode}/{date}/{leaveLock}")]
        public async Task<IActionResult> SetLeaveLock(string productCode, int lineCode, DateTime date, bool leaveLock)
        {
            var auth = await _userService.GetUserById(User.GetUserId());
            if (!auth.LockLeaveCode)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = leaveLock == true ? "Không có quyền khóa" : "Không có quyền mở khóa";
                return BadRequest(_responseDto);
            }
            var additionalOutputs = await _additionalOutputService.GetByLine(lineCode, date);
            foreach (var additionalOutput in additionalOutputs)
            {
                additionalOutput.LeaveLock = leaveLock;
                _additionalOutputService.Update(additionalOutput);
            }

            if (await _userService.SaveAllChange())
            {
                _responseDto.Message = leaveLock == true ? "Khóa thành công" : "Mở khóa thành công";
                return Ok(_responseDto);
            }
            _responseDto.IsSuccess = false;
            _responseDto.Message = "Lỗi trong quá trình khóa";
            return BadRequest(_responseDto);
        }

        [Authorize]
        [HttpPut("set-leave-lock/{leaveLock}")]
        public async Task<IActionResult> SetLeaveLock2(bool leaveLock, [FromQuery] ProductivityParams productivityParams)
        {
            var auth = await _userService.GetUserById(User.GetUserId());
            if (!auth.LockLeaveCode)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = leaveLock == true ? "Không có quyền khóa" : "Không có quyền mở khóa";
                return BadRequest(_responseDto);
            }
            var additionalOutputs = await _additionalOutputService.GetByLine(productivityParams.LineCode, productivityParams.DateTime);
            foreach (var additionalOutput in additionalOutputs)
            {
                additionalOutput.LeaveLock = leaveLock;
                _additionalOutputService.Update(additionalOutput);
            }

            if (await _userService.SaveAllChange())
            {
                _responseDto.Message = leaveLock == true ? "Khóa thành công" : "Mở khóa thành công";
                return Ok(_responseDto);
            }
            _responseDto.IsSuccess = false;
            _responseDto.Message = "Lỗi trong quá trình khóa";
            return BadRequest(_responseDto);
        }

        [HttpGet("test/{productCode}/{lineCode}/{date}")]
        public async Task<IActionResult> test(string productCode, int lineCode, DateTime date)
        {
            var department = await _hrPhongBanService.GetHrPhongBanByLineCode(lineCode);
            var userCodesInDepartment = await _hrNhanVienLichSuChuyenPhongService.GetUserCodeByDepartmentAndDate(department.Id, date);
            var ldv = await _hrNhanVienChamCongHangNgayService.GetLdvAsync(userCodesInDepartment, DateOnly.FromDateTime(date));
            ldv = ldv.Where(x => x.LeaveCode != "VT" && x.LeaveCode != "KC").ToList();
            var stv = ldv.Select(x => x.SoThe).ToList();
            List<string> userCodes = new List<string>();
            foreach (var userCode in userCodesInDepartment)
            {
                bool isAssignment = await _assignmentService.CheckAssignmentsUserByDayAsync(userCode, date.Date);
                bool isLeader = await _hrNhanVienService.CheckLeaderAsync(userCode);

                if (isAssignment)
                    continue;
                if (isLeader)
                    continue;
                if(stv.Contains(userCode))
                    continue;

                userCodes.Add(userCode);
            }
            _responseDto.Result = new {
                userCodesInDepartment,
                stv,
                userCodes };
            _responseDto.Message = "Danh sách người dùng không có sản lượng";
            return Ok(_responseDto);
        }

        [HttpGet("confirmation-warning/{productCode}/{lineCode}/{date}")]
        public async Task<IActionResult> ConfirmtionWaring(string productCode, int lineCode, DateTime date)
        {
            var assignmentsTask = _assignmentService.GetAssignmentsAsync(lineCode, productCode, date.Date);
            var departmentTask = _hrPhongBanService.GetHrPhongBanByLineCodeAsync(lineCode);
            var additionalOutputTask = _additionalOutputService.GetAdditionalOutputAsync(productCode, lineCode, date);
            await Task.WhenAll(assignmentsTask, departmentTask, additionalOutputTask);
            var assignments = assignmentsTask.Result;
            var department = departmentTask.Result;
            var additionalOutput = additionalOutputTask.Result;

            var userCodesInAssignment = assignments.Select(x=>x.SoThe).Distinct().ToList();
            var userCodesInDepartment = await _hrNhanVienLichSuChuyenPhongService.GetUserCodeByDepartmentAndDateAsync(department.Id, date);

            var dhId = await _dmSanPhamService.GetDhIdByProductCode(productCode);
            var chuyen = await _chuyenService.GetChuyenByCode(lineCode);
            var tongMayRa = await _eGmfContext.SoLuongMayRa(dhId, chuyen.IdChuyenOmm ?? 0, date.Date);

            if (assignments == null || assignments.Count == 0)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Not found";
                return NotFound(_responseDto);
            }
            var resultTask1 = AbsentButStillTimekeeping(userCodesInAssignment, date);
            var resultTask2 = GoToWorkButNotTimekeeping(userCodesInDepartment, date);
            var resultTask3 = NoOutput(assignments);
            var resultTask4 = TheTimeDoesNotCoincide(productCode, lineCode, date);
            var resultTask5 = WrongOutput(assignments, additionalOutput, tongMayRa);
            await Task.WhenAll(resultTask1, resultTask2, resultTask3, resultTask4, resultTask5);

            var resultList = new List<string>();
            resultList.AddRange(resultTask1.Result);
            resultList.AddRange(resultTask2.Result);
            resultList.AddRange(resultTask3.Result);
            resultList.AddRange(resultTask4.Result);
            resultList.AddRange(resultTask5.Result);

            if (resultList.Count == 0)
            {
                _responseDto.IsSuccess = false;
                return Ok(_responseDto);
            }

            _responseDto.Result = resultList;
            return Ok(_responseDto);
        }

        [HttpGet("confirmation-warning")]
        public async Task<IActionResult> ConfirmtionWaring2([FromQuery] ProductivityParams productivityParams)
        {
            var assignmentsTask = _assignmentService.GetAssignmentsAsync(productivityParams.LineCode, productivityParams.ProductCode, productivityParams.DateTime);
            var departmentTask = _hrPhongBanService.GetHrPhongBanByLineCodeAsync(productivityParams.LineCode);
            var additionalOutputTask = _additionalOutputService.GetAdditionalOutputAsync(productivityParams.ProductCode, productivityParams.LineCode, productivityParams.DateTime);
            await Task.WhenAll(assignmentsTask, departmentTask, additionalOutputTask);
            var assignments = assignmentsTask.Result;
            var department = departmentTask.Result;
            var additionalOutput = additionalOutputTask.Result;

            var userCodesInAssignment = assignments.Select(x => x.SoThe).Distinct().ToList();
            var userCodesInDepartment = await _hrNhanVienLichSuChuyenPhongService.GetUserCodeByDepartmentAndDateAsync(department.Id, productivityParams.DateTime);

            var dhId = await _dmSanPhamService.GetDhIdByProductCode(productivityParams.ProductCode);
            var chuyen = await _chuyenService.GetChuyenByCode(productivityParams.LineCode);
            var tongMayRa = await _eGmfContext.SoLuongMayRa(dhId, chuyen.IdChuyenOmm ?? 0, productivityParams.DateTime);

            if (assignments == null || assignments.Count == 0)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Not found";
                return NotFound(_responseDto);
            }
            var resultTask1 = AbsentButStillTimekeeping(userCodesInAssignment, productivityParams.DateTime);
            var resultTask2 = GoToWorkButNotTimekeeping(userCodesInDepartment, productivityParams.DateTime);
            var resultTask3 = NoOutput(assignments);
            var resultTask4 = TheTimeDoesNotCoincide(productivityParams.ProductCode, productivityParams.LineCode, productivityParams.DateTime);
            var resultTask5 = WrongOutput(assignments, additionalOutput, tongMayRa);
            await Task.WhenAll(resultTask1, resultTask2, resultTask3, resultTask4, resultTask5);

            var resultList = new List<string>();
            resultList.AddRange(resultTask1.Result);
            resultList.AddRange(resultTask2.Result);
            resultList.AddRange(resultTask3.Result);
            resultList.AddRange(resultTask4.Result);
            resultList.AddRange(resultTask5.Result);
            //if (additionalOutput.SAM == null)
            //{
            //    resultList.Add("Chưa có SAM");
            //}
            //else
            //{

            //    var sam = additionalOutput.SAM;
            //    var stages = assignments.Select(x => new { x.TenCongDoan, x.ThoiGian }).Distinct().ToList();
            //    var samByStages = stages.Sum(x => x.ThoiGian);
            //    if (sam != samByStages)
            //        resultList.Add("SAM không khớp với tổng thời gian các công đoạn");
            //}
            if (resultList.Count == 0)
            {
                _responseDto.IsSuccess = false;
                return Ok(_responseDto);
            }

            _responseDto.Result = resultList;
            return Ok(_responseDto);
        }

        [HttpGet("get-sam")]
        public async Task<IActionResult> GetSam([FromQuery] ProductivityParams productivityParams)
        {
            var additionalOutput = await _additionalOutputService.GetAdditionalOutput(productivityParams.ProductCode, productivityParams.LineCode, productivityParams.DateTime);
            
            if (additionalOutput == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Not found";
                return NotFound(_responseDto);
            }

            var assignments = await _assignmentService.GetAssignmentsAsync(productivityParams.LineCode, productivityParams.ProductCode, productivityParams.DateTime);
            var samStages = assignments.Select(x => new { x.MaCongDoan, x.ThoiGian }).Distinct().ToList();
            var samByStages = samStages.Sum(x => x.ThoiGian);
            var sdcTCdIds = assignments.Select(x => x.SdcTCdId).Distinct().ToList();
            
            var quiTrinhCongNgheChiTiets = await _nvQuiTrinhCongNgheChiTietService.GetByQTCN(additionalOutput.QuiTrinhCongNgheId);
            var stageIdsByQTCN = quiTrinhCongNgheChiTiets.Select(x => x.CongDoanChuan.ToString()).Distinct().ToList();
            var congDoanChuans = await _dmCongDoanChuanService.GetByIds(stageIdsByQTCN);

            var stageCodes = assignments.Select(x=>x.MaCongDoan.Trim().ToUpper()).Distinct().ToList();
            var stageCodesByQTCN = congDoanChuans.Select(x => x.MaCongDoan.Trim().ToUpper()).Distinct().ToList();

            var redundantStageCodes = stageCodes.Except(stageCodesByQTCN).ToList();
            var missingStageCodes = stageCodesByQTCN.Except(stageCodes).ToList();

            var redundantStages = await _dmCongDoanChuanService.GetMaCDByCodes(redundantStageCodes!);
            var missingStages = await _dmCongDoanChuanService.GetMaCDByCodes(missingStageCodes!);

            var redundantStageMessages = redundantStages.Select(x => x.MaCongDoan + " - " + x.TenCongDoan).ToList();
            var missingStageMessages = missingStages.Select(x => x.MaCongDoan + " - " + x.TenCongDoan).ToList();

            bool isEqual = samByStages == additionalOutput.SAM;
            if (samByStages == additionalOutput.SAM)
            {
                _responseDto.Message = "SAM khớp với tổng thời gian các công đoạn";
            }
            else
            {
                _responseDto.Message = "SAM không khớp với tổng thời gian các công đoạn";
            }
            _responseDto.Result = new { additionalOutput.SAM, samByStages, redundantStageMessages, missingStageMessages };
            return Ok(_responseDto);
        }

        [HttpPost("all")]
        public async Task<IActionResult> AddAll()
        {
            var assignments = await _assignmentService.GetAssignments();
            var product = assignments.Select(x => new { x.MaSanPham, x.MaChuyen, x.Date })
                .Distinct()
                .OrderBy(x => x.Date).ThenBy(x => x.MaChuyen).ThenBy(x => x.MaSanPham)
                .ToList();

            foreach (var item in product)
            {
                if (!await _additionalOutputService.CheckAdditionalOutput(item.MaSanPham, item.MaChuyen ?? 0, item.Date))
                {
                    _additionalOutputService.Add(new AdditionalOutput
                    {
                        ProductCode = item.MaSanPham,
                        LineCode = item.MaChuyen ?? 0,
                        Date = item.Date.Date,
                        Quantity = 0
                    });
                }
            }

            if (await _userService.SaveAllChange())
            {
                _responseDto.Result = product;
                return Ok(_responseDto);
            }

            _responseDto.IsSuccess = false;
            return Ok(_responseDto);
        }

        [Authorize(Roles = "EDIT_ADDITIONAL_OUTPUT")]
        [HttpPut]
        public async Task<IActionResult> Update([FromBody]AdditionalOutputDto additionalOutputDto)
        {
            var additionalOutput = await _additionalOutputService.GetAdditionalOutput(additionalOutputDto.ProductCode, additionalOutputDto.LineCode, additionalOutputDto.Date);
            if (additionalOutput == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Not found";
                return NotFound(_responseDto);
            }
            additionalOutput.Quantity = additionalOutputDto.Quantity;
            _additionalOutputService.Update(additionalOutput);
            if(await _userService.SaveAllChange())
            {
                _responseDto.Message = "Update successful";
                return Ok(_responseDto);
            }

            _responseDto.IsSuccess = false;
            _responseDto.Message = "Error while updating";
            return Ok(_responseDto);
        }

        [HttpPut("update-sam")]
        public async Task<IActionResult> UpdateSam([FromQuery] ProductivityParams productivityParams)
        {
            var additionalOutput = await _additionalOutputService.GetAdditionalOutput(productivityParams.ProductCode, productivityParams.LineCode, productivityParams.DateTime);
            if (additionalOutput == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Not found";
                return NotFound(_responseDto);
            }
            if(additionalOutput.QuiTrinhCongNgheId == null)
            {
                var assignments = await _assignmentService.GetAssignmentsAsync(productivityParams.LineCode, productivityParams.ProductCode, productivityParams.DateTime);
                var sdcId = assignments.FirstOrDefault()!.SdcId;
                var nvSoDoChuyen = await _nvSoDoChuyenService.Get(sdcId!);
                additionalOutput.QuiTrinhCongNgheId = nvSoDoChuyen.QuiTrinh.ToString(); ;
            }
            var quiTrinhCongNghe = await _nvQuiTrinhCongNgheService.GetById(additionalOutput.QuiTrinhCongNgheId!.ToString());
            additionalOutput.SAM = quiTrinhCongNghe?.ThoiGianCheTao ?? 0;
            _additionalOutputService.Update(additionalOutput);
            if (await _userService.SaveAllChange())
            {
                _responseDto.Message = "Update successful";
                return Ok(_responseDto);
            }
            _responseDto.IsSuccess = false;
            _responseDto.Message = "Error whilie updating";
            return Ok(_responseDto);
        }

        [Authorize(Roles = "LOCK_ASSIGNMENT")]
        [HttpPut("confirm/{productCode}/{lineCode}/{date}/{isConfirm}")]
        public async Task<IActionResult> Confirm(string productCode, int lineCode, DateTime date, bool isConfirm)
        {
            var user = await _userService.GetUserById(User.GetUserId());
            if (user == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Chưa đăng ký tài khoản";
                return NotFound(_responseDto);
            }

            if (!isConfirm && user.Unlock == false)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Không có quyền mở khóa";
                return BadRequest(_responseDto);
            }

            var additionalOutput = await _additionalOutputService.GetAdditionalOutput(productCode, lineCode, date);
            if (additionalOutput == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Not found";
                return NotFound(_responseDto);
            }
            additionalOutput.IsConfirm = isConfirm;

            _additionalOutputService.Update(additionalOutput);
            if (await _userService.SaveAllChange())
            {
                _responseDto.Message = "Update successful";
                return Ok(_responseDto);
            }

            _responseDto.IsSuccess = false;
            _responseDto.Message = "Error while updating";
            return Ok(_responseDto);
        }

        [Authorize(Roles = "LOCK_ASSIGNMENT")]
        [HttpPut("confirm/{isConfirm}")]
        public async Task<IActionResult> Confirm2(bool isConfirm, [FromQuery] ProductivityParams productivityParams)
        {
            var user = await _userService.GetUserById(User.GetUserId());
            if (user == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Chưa đăng ký tài khoản";
                return NotFound(_responseDto);
            }

            if (!isConfirm && user.Unlock == false)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Không có quyền mở khóa";
                return BadRequest(_responseDto);
            }

            var additionalOutput = await _additionalOutputService.GetAdditionalOutput(productivityParams.ProductCode, productivityParams.LineCode, productivityParams.DateTime);
            if (additionalOutput == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Not found";
                return NotFound(_responseDto);
            }
            additionalOutput.IsConfirm = isConfirm;

            _additionalOutputService.Update(additionalOutput);
            if (await _userService.SaveAllChange())
            {
                _responseDto.Message = "Update successful";
                return Ok(_responseDto);
            }

            _responseDto.IsSuccess = false;
            _responseDto.Message = "Error while updating";
            return Ok(_responseDto);
        }

        private async Task<List<string>> TheTimeDoesNotCoincide(string productCode, int lineCode, DateTime date)
        {
            if (date < new DateTime(2025, 1, 22))
            {
                return new List<string>();
            }

            List<string> result = new();
            List<Task> tasks = new();
            var employeeScansTask = _employeeScanService.GetEmployeeScansByLineAsync(lineCode, date.Date);
            var assignmentsTask = _assignmentService.GetAssignmentsByOrtherLineAsync(lineCode, date);
            await Task.WhenAll(employeeScansTask, assignmentsTask);

            var employeeScans = employeeScansTask.Result;
            var assignments = assignmentsTask.Result;
            var userCodesByAssignment = assignments.Select(x => x.SoThe).Distinct().ToList();
            var userCodesByScan = employeeScans.Select(x => x.UserCode).Distinct().ToList();
            var userCodesOnlyInScan = userCodesByScan.Except(userCodesByAssignment).ToList();
            foreach (var userCode in userCodesOnlyInScan)
            {
                tasks.Add(Task.Run(async () =>
                {
                    var fromLineCode = await GetLineCode(userCode, date);
                    if (fromLineCode != lineCode)
                    {
                        var user = await _userService.GetUserByCodeAsync(userCode);
                        result.Add(user.Code + " - " + user.FullName + ": Đã quét thẻ nhưng không chấm sản lượng");
                    }
                }));
            }
            var assignmentByProduct = assignments.Where(x => x.MaSanPham == productCode).ToList();
            foreach (var assignment in assignmentByProduct)
            {
                tasks.Add(Task.Run(async () =>
                {
                    var employeeScansByUser = employeeScans.Where(x => x.UserCode == assignment.SoThe).ToList();
                    var user = await _userService.GetUserByCodeAsync(assignment.SoThe);
                    if (!employeeScansByUser.Any())
                    {
                        result.Add(user.Code + " - " + user.FullName + ": Chưa quét thẻ");
                    }
                    else
                    {
                        bool isMinEndTime = employeeScansByUser.Any(x => x.CheckOut == null);
                        bool isEnoughTime = employeeScansByUser
                            .Where(x => x.CheckIn.HasValue && x.CheckOut.HasValue)
                            .Any(x => x.CheckOut.Value - x.CheckIn.Value < TimeSpan.FromMinutes(2));

                        if (isMinEndTime)
                        {
                            result.Add(user.Code + " - " + user.FullName + ": Chưa rời chuyền");
                        }
                        if (isEnoughTime)
                        {
                            result.Add(user.Code + " - " + user.FullName + ": Thời gian quét thẻ không đủ");
                        }

                    }
                }));
            }
            await Task.WhenAll(tasks);
            return result.Distinct().ToList();
        }

        private async Task<List<string>> AbsentButStillTimekeeping(List<string> userCodes, DateTime date)
        {
            List<string> result = new();
            List<Task> tasks = new();
            var ldv = await _hrNhanVienChamCongHangNgayService.GetLdvAsync(userCodes, DateOnly.FromDateTime(date));
            ldv = ldv.Where(x => x.LeaveCode != "VT" && x.LeaveCode != "KC").ToList();
            var userCodesNotWord = ldv.Select(x => x.SoThe).Distinct().ToList();
            var users = await _userService.GetApplicationUsersByCodesAsync(userCodesNotWord);

            foreach (var user in users)
            {
                tasks.Add(Task.Run(async () =>
                {
                    result.Add(user.Code + " - " + user.FullName + ": Không đi làm nhưng được chấm công");
                }));
            }
            await Task.WhenAll(tasks);
            return result;
        }

        private async Task<List<string>> GoToWorkButNotTimekeeping(List<string> userCodes, DateTime date)
        {
            List<string> result = new List<string>();
            List<Task> tasks = new();
            var ldv = await _hrNhanVienChamCongHangNgayService.GetLdvAsync(userCodes, DateOnly.FromDateTime(date));
            ldv = ldv.Where(x => x.LeaveCode != "VT" && x.LeaveCode != "KC").ToList();
            var stv = ldv.Select(x => x.SoThe).ToList();
            var users = await _userService.GetApplicationUsersByCodesAsync(userCodes);
            foreach (var user in users)
            {
                tasks.Add(Task.Run(async () =>
                {
                    bool isAssignment = await _assignmentService.CheckAssignmentsUserByDayAsync(user.Code, date.Date);
                    bool isLeader = await _hrNhanVienLichSuChuyenPhongViTriService.CheckLeaderAsync(user.Code, date.Date);

                    if (!stv.Contains(user.Code) && !isAssignment && !isLeader)
                    {
                        result.Add(user.Code + " - " + user.FullName + ": Đi làm nhưng không ghi nhận sản lượng");
                    }
                }));
            }
            await Task.WhenAll(tasks);
            return result;
        }

        private async Task<List<string>> NoOutput(List<Assignment> assignments)
        {
            List<string> result = new List<string>();
            List<Task> tasks = new();
            var assignmentNotOutput = assignments.Where(x => (x.SanLuongCaNhan + x.BoSung) == 0).ToList();
            var userCodesNotOutput = assignmentNotOutput.Select(x => x.SoThe).Distinct();
            foreach (var userCode in userCodesNotOutput)
            {
                tasks.Add(Task.Run(async () =>
                {
                    var user = await _userService.GetUserByCodeAsync(userCode);
                    result.Add(user.Code + " - " + user.FullName + ": Sản lượng bằng 0");
                }));
            }
            await Task.WhenAll(tasks);
            return result;
        }

        private async Task<List<string>> WrongOutput(List<Assignment> assignments, AdditionalOutput additionalOutput, int tongMayRa)
        {
            List<string> result = new List<string>();
            List<Task> tasks = new();
            
            var output = tongMayRa + additionalOutput.Quantity;
            var stages = assignments.Select(x => new { x.TenCongDoan, x.TenTram }).Distinct().ToList();
            foreach (var stage in stages)
            {
                tasks.Add(Task.Run(() =>
                {
                    var assignmentsByStage = assignments.Where(x => x.TenCongDoan == stage.TenCongDoan && x.TenTram == stage.TenTram).ToList();
                    var stageCode = assignmentsByStage.First().MaCongDoan;
                    var outputByStage = assignmentsByStage.Sum(x => x.SanLuongCaNhan);
                    if (outputByStage < output)
                    {
                        result.Add(stageCode + " - " + stage.TenCongDoan + ": Thiếu sản lượng");
                    }
                    if (outputByStage > output)
                    {
                        result.Add(stageCode + " - " + stage.TenCongDoan + ": Dư sản lượng");
                    }
                }));
            }
            await Task.WhenAll(tasks);
            return result;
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

    }
}
