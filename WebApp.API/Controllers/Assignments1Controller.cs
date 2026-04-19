using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Hosting;
using OfficeOpenXml;
using System;
using System.Security.Cryptography;
using WebApp.API.Data;
using WebApp.API.Dtos;
using WebApp.API.Entities;
using WebApp.API.Entities_eGMF;
using WebApp.API.Entities_HiPro;
using WebApp.API.Entities_HiTimeSheet;
using WebApp.API.Extensions;
using WebApp.API.Helpers;
using WebApp.API.Service_HiPro.IService_HiPro;
using WebApp.API.Service_HiTimeSheet.IService_HiTimeSheet;
using WebApp.API.Services;
using WebApp.API.Services.IServices;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace WebApp.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    public class Assignments1Controller : ControllerBase
    {
        private readonly EGmfContext _eGmfContext;
        private readonly IDmLaoDongService _dmLaoDongService;
        private readonly IDmChuyenService _chuyenService;
        private readonly INvSoDoChuyenTramService _nvSoDoChuyenTramService;
        private readonly INvSoDoChuyenTramCongDoanService _nvSoDoChuyenTramCongDoanService;
        private readonly INvSoDoChuyenTramLaoDongService _nvSoDoChuyenTramLaoDongService;
        private readonly INvSoDoChuyenService _nvSoDoChuyenService;
        private readonly INvQuiTrinhCongNgheChiTietService _nvQuiTrinhCongNgheChiTietService;
        private readonly IAuthService _authService;
        private readonly IAssignmentService _assignmentService;
        private readonly IDmCongDoanChuanService _congDoanChuanService;
        private readonly IBaoCaoNangSuatNgayService _baoCaoNangSuatNgayService;
        private readonly IUserService _userService;
        private readonly ILogService _logService;
        private readonly IMapper _mapper;
        private readonly IDmSanPhamService _dmSanPhamService;
        private readonly IDmChuyenService _dmChuyenService;
        private readonly IHrPhongBanService _hrPhongBanService;
        private readonly IHrNhanVienService _hrNhanVienService;
        private readonly IAdditionalOutputService _additionalOutputService;
        private readonly ILineDiagramScheduleService _lineDiagramScheduleService;
        private readonly IHrNhanVienChamCongHangNgayService _hrNhanVienChamCongHangNgayService;
        private readonly IHrNhanVienLichSuChuyenPhongService _hrNhanVienLichSuChuyenPhongService;
        private readonly IEmployeeScanService _employeeScanService;
        protected ResponseDto _responseDto;
        private static readonly SemaphoreSlim Semaphore = new SemaphoreSlim(1, 1);

        public Assignments1Controller(IAssignmentService assignment, IMapper mapper, INvSoDoChuyenTramService nvSoDoChuyenTramService, IUserService userService, IDmCongDoanChuanService congDoanChuanService, ILogService logService, IBaoCaoNangSuatNgayService baoCaoNangSuatNgayService, IAuthService authService, EGmfContext eGmfContext, IDmSanPhamService dmSanPhamService, IDmLaoDongService dmLaoDongService, INvQuiTrinhCongNgheChiTietService nvQuiTrinhCongNgheChiTietService, INvSoDoChuyenService nvSoDoChuyenService, IDmChuyenService chuyenService, INvSoDoChuyenTramCongDoanService nvSoDoChuyenTramCongDoanService, IHrPhongBanService hrPhongBanService, IHrNhanVienService hrNhanVienService, IDmChuyenService dmChuyenService, IAdditionalOutputService additionalOutputService, ILineDiagramScheduleService lineDiagramScheduleService, IHrNhanVienChamCongHangNgayService hrNhanVienChamCongHangNgayService, IHrNhanVienLichSuChuyenPhongService hrNhanVienLichSuChuyenPhongService, INvSoDoChuyenTramLaoDongService nvSoDoChuyenTramLaoDongService, IEmployeeScanService employeeScanService)
        {
            _assignmentService = assignment;
            _mapper = mapper;
            _responseDto = new ResponseDto();
            _nvSoDoChuyenTramService = nvSoDoChuyenTramService;
            _userService = userService;
            _congDoanChuanService = congDoanChuanService;
            _logService = logService;
            _baoCaoNangSuatNgayService = baoCaoNangSuatNgayService;
            _authService = authService;
            _eGmfContext = eGmfContext;
            _dmSanPhamService = dmSanPhamService;
            _dmLaoDongService = dmLaoDongService;
            _nvQuiTrinhCongNgheChiTietService = nvQuiTrinhCongNgheChiTietService;
            _nvSoDoChuyenService = nvSoDoChuyenService;
            _chuyenService = chuyenService;
            _nvSoDoChuyenTramCongDoanService = nvSoDoChuyenTramCongDoanService;
            _hrPhongBanService = hrPhongBanService;
            _hrNhanVienService = hrNhanVienService;
            _dmChuyenService = dmChuyenService;
            _additionalOutputService = additionalOutputService;
            _lineDiagramScheduleService = lineDiagramScheduleService;
            _hrNhanVienChamCongHangNgayService = hrNhanVienChamCongHangNgayService;
            _hrNhanVienLichSuChuyenPhongService = hrNhanVienLichSuChuyenPhongService;
            _nvSoDoChuyenTramLaoDongService = nvSoDoChuyenTramLaoDongService;
            _employeeScanService = employeeScanService;
        }

        //[Authorize(Policy = "LeaderPolicy")]
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] Assignment1Params assignment1Params)
        {
            var assignments = await _assignmentService.GetAssignments(assignment1Params);

            Response.AddPaginationHeader(new PaginationHeader(
                assignments.CurrentPage, assignments.PageSize, assignments.TotalCount, assignments.TotalPages));
            var tasks = new List<Task>();
            foreach (var assignment in assignments)
            {
                tasks.Add(Task.Run(async () =>
                {
                    if (assignment.ThuocChuyen <= 0)
                    {
                        assignment.ThuocChuyen = null;
                    }

                    var lineCode = await GetLineCode(assignment.SoThe, assignment1Params.Ngay);
                    var dmChuyen = await _dmChuyenService.GetChuyenByCodeAsync(lineCode);
                    if (dmChuyen != null)
                    {
                        assignment.User!.LineCode = dmChuyen.MaChuyen;
                        assignment.User.LineName = dmChuyen.TenChuyen;
                    }
                }));
            }
            await Task.WhenAll(tasks);
            _responseDto.Result = assignments;
            return Ok(_responseDto);
        }
  
        [HttpGet("users-by-date/{date}")]
        public async Task<IActionResult> UsersByDate(DateTime date, [FromQuery] UsersByDateDto usersByDateDto)
        {
            var assignments = await _assignmentService.GetAssignmentsByDate(date);
            if(usersByDateDto.SoThe != null)
            {
                assignments = assignments.Where(x=>x.SoThe.Contains(usersByDateDto.SoThe)).ToList();
            }
            if(usersByDateDto.TuChuyen != null)
            {
                assignments = assignments.Where(x => x.ThuocChuyen == usersByDateDto.TuChuyen).ToList();
            }
            if (usersByDateDto.DenChuyen != null)
            {
                assignments = assignments.Where(x => x.MaChuyen == usersByDateDto.DenChuyen).ToList();
            }
            if (usersByDateDto.LeaveCode != null)
            {
                assignments = assignments.Where(x => x.LeaveCode == usersByDateDto.LeaveCode).ToList();
            }
            var users = assignments.Select(x => new
            {
                x.SoThe,
                tuChuyen = x.ThuocChuyen < 0 ? null : x.ThuocChuyen,
                denChuyen = x.MaChuyen,
                x.LeaveCode,
                x.Date
            });
            _responseDto.Result = users.Distinct();
            return Ok(_responseDto);
        }

        [Authorize]
        [HttpGet("diary-of-labor-assignmen")]
        public async Task<IActionResult> DiaryOfLaborAssignment([FromQuery] DateTime date)
        {
            var user = await _userService.GetUserById(User.GetUserId());
            if (user == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "User not found";
                return NotFound(_responseDto);
            }
            var assignments = await _assignmentService.GetLoanAssignments(user.Code!, date);
            if (assignments.Count <= 0)
            {
                _responseDto.Message = "There is no assignment during the day";
                return Ok(_responseDto);
            }

            _responseDto.Result = assignments;
            return Ok(_responseDto);
        }

        [Authorize(Policy = "LeaderPolicy")]
        [HttpGet("diary-of-labor-assignment-by-line/{linecode}/{userCode}")]
        public async Task<IActionResult> DiaryOfLaborAssignmentByLine(int linecode, string userCode, [FromQuery] DateTime date)
        {
            var assignments = await _assignmentService.GetLoanAssignments(userCode, linecode, date);
            if (assignments.Count <= 0)
            {
                _responseDto.Message = "There is no assignment during the day";
                return Ok(_responseDto);
            }
            var assignmentDto = _mapper.Map<List<AssignmentDto>>(assignments);
            foreach(var assignment in assignmentDto)
            {
                assignment.User = _mapper.Map<UserDto>(await _userService.GetUserByCode(userCode));
            }
            _responseDto.Result = assignmentDto;
            return Ok(_responseDto);
        }

        [HttpGet("product-code-by-date/{lineCode}/{date}")]
        public async Task<IActionResult> GetProductCode(int lineCode, DateTime date)
        {
            var productCode = await _assignmentService.GetProductCodeByDate(date, lineCode);
            if (productCode == null)
            {
                return NoContent();
            }

            _responseDto.Result = productCode;
            return Ok(_responseDto);
        }

        [Authorize(Policy = "LeaderPolicy")]
        [HttpGet("list-assignment")]
        public async Task<IActionResult> GetAssignment([FromQuery] Assignment1Params assignment1Params)
        {
            var assignments1 = await _assignmentService.GetAssignmentsForTheDay(assignment1Params);
            var congDoans = await _congDoanChuanService.GetMaCDByCodes(assignments1.Select(x => x.MaCongDoan).Distinct().ToList());

            List<ExcelAssignmentDto> excelAssignments = new List<ExcelAssignmentDto>();
                assignments1 = assignments1.Where(x =>
                x.MaSanPham == assignment1Params.MaSanPham &&
                x.Date.Date == assignment1Params.Ngay.Date &&
                x.MaChuyen == assignment1Params.MaChuyen
                ).OrderBy(x => x.TenTram)
                .ThenBy(x => x.MaCongDoan)
                .ThenByDescending(x => x.IsDefault)
                .ToList();

            foreach (var assignment1 in assignments1)
            {
                excelAssignments.Add(new ExcelAssignmentDto
                {
                    Id = assignment1.Id,
                    MaSanPham = assignment1.MaSanPham,
                    SoPhieu = assignment1.SoPhieu,
                    MaChuyen = assignment1.MaChuyen,
                    TenTram = assignment1.TenTram,
                    MaCongDoan = assignment1.MaCongDoan,
                    TenCongDoan = congDoans.FirstOrDefault(x => x.MaCongDoan == assignment1.MaCongDoan)!.TenCongDoan!,
                    SoThe = assignment1.SoThe,
                    ThoiGian = assignment1.ThoiGian,
                    ThoiGianSauTach = assignment1.ThoiGianSauTach,
                    StartTime = assignment1.StartTime,
                    EndTime = assignment1.EndTime,

                    Stt = assignment1.Stt,
                    ThuocChuyen = assignment1.ThuocChuyen,
                    SdcId = assignment1.SdcId,
                    CapBac = assignment1.CapBac,
                    DinhMucSL = assignment1.DinhMucSL,
                    SanLuongSauTach = assignment1.SanLuongSauTach,
                    SanLuongCaNhan = assignment1.SanLuongCaNhan + assignment1.BoSung,
                    TachGhep = assignment1.TachGhep,
                    IsDefault = assignment1.IsDefault,
                    UpdateTime = assignment1.UpdateTime,
                    Date = assignment1.Date,
                });
            }

            _responseDto.Result = excelAssignments;
            return Ok(_responseDto);
        }

        [Authorize(Policy = "LeaderPolicy")]
        [HttpGet("list-assignment-for-several-days/{lineCode}/{start}/{end}")]
        public async Task<IActionResult> GetAssignmentForSeveralDays(int lineCode, DateTime start, DateTime end, [FromQuery] AssignmentsForSeveralDayParams assignmentsForSeveralDayParams)
        {
            var assignments1 = await _assignmentService.GetAssignmentsForSeveralDays(lineCode, start, end, assignmentsForSeveralDayParams);

            var congDoans = await _congDoanChuanService.GetMaCDByCodes(assignments1.Select(x => x.MaCongDoan).Distinct().ToList());

            var excelAssignments = assignments1.Select(assignment1 => new ExcelAssignmentForSeveralDaysDto
            {
                Id = assignment1.Id,
                Ngay = assignment1.StartTime.Date,
                MaChuyen = assignment1.MaChuyen,
                SoThe = assignment1.SoThe,
                NangSuat = assignment1.SanLuongCaNhan,
                TongSoGiay = (assignment1.EndTime - assignment1.StartTime).TotalSeconds,

            }).ToList();
            _responseDto.Result = excelAssignments;
            return Ok(_responseDto);
        }

        [Authorize(Policy = "LeaderPolicy")]
        [HttpGet("{id}")]
        public async Task<IActionResult> Get(long id)
        {
            var assignment = await _assignmentService.GetAssignment(id);
            if (assignment == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Assignment not found";
                return NotFound(_responseDto);
            }
            if (assignment.ThuocChuyen < 0)
            {
                assignment.ThuocChuyen = null;
            }
            _responseDto.Result = _mapper.Map<AssignmentDto>(assignment);
            return Ok(_responseDto);
        }

        [Authorize(Policy = "LeaderPolicy")]
        [HttpGet("assignment-user")]
        public async Task<IActionResult> GetAssignmentByUser()
        {
            var user = await _userService.GetUserById(User.GetUserId());
            if (user == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "You need login";
                return BadRequest(_responseDto);
            }
            var assignments = await _assignmentService.GetAssignmentByUser(user.Code!);
            if (assignments == null)
            {
                _responseDto.Message = "You have not been assigned yet";
                return Ok(_responseDto);
            }

            _responseDto.Result = assignments;
            return Ok(_responseDto);
        }

        //[Authorize(Policy = "LeaderPolicy")]
        [HttpGet("line-productivity/{productCode}/{lineCode}")]
        public async Task<IActionResult> LineProductivity(string productCode, int lineCode, [FromQuery] DateTime? dateTime)
        {
            var date = dateTime ?? DateTime.Now;
            var dhId = await _dmSanPhamService.GetDhIdByProductCode(productCode);
            var chuyen = await _chuyenService.GetChuyenByCode(lineCode);
            var productivity = await _eGmfContext.SoLuongMayRa(dhId, chuyen.IdChuyenOmm ?? 0, date);
            var additionalOutput = await _additionalOutputService.GetAdditionalOutput(productCode, lineCode, date);
            if (additionalOutput != null && additionalOutput.TotalOutput != productivity)
            {
                additionalOutput.TotalOutput = productivity;
                _additionalOutputService.Update(additionalOutput);
                await _userService.SaveAllChange();
            }
            _responseDto.Result = productivity;
            return Ok(_responseDto);
        }

        [HttpGet("line-productivity")]
        public async Task<IActionResult> LineProductivity2([FromQuery] ProductivityParams productivityParams)
        {
            var dhId = await _dmSanPhamService.GetDhIdByProductCode(productivityParams.ProductCode);
            var chuyen = await _chuyenService.GetChuyenByCode(productivityParams.LineCode);
            var productivity = await _eGmfContext.SoLuongMayRa(dhId, chuyen.IdChuyenOmm ?? 0, productivityParams.DateTime);
            var additionalOutput = await _additionalOutputService.GetAdditionalOutput(productivityParams.ProductCode, productivityParams.LineCode, productivityParams.DateTime);
            if (additionalOutput != null && additionalOutput.TotalOutput != productivity)
            {
                additionalOutput.TotalOutput = productivity;
                _additionalOutputService.Update(additionalOutput);
                await _userService.SaveAllChange();
            }
            _responseDto.Result = productivity;
            return Ok(_responseDto);
        }

        //[HttpPut("personal-productivity/{productCode}/{lineCode}")]
        //public async Task<IActionResult> PersonalProductivity(string productCode, int lineCode, [FromQuery] DateTime? dateTime)
        //{
        //    var date = dateTime ?? DateTime.Now;
        //    var chuyen = await _chuyenService.GetChuyenByCode(lineCode);
        //    var dhId = await _dmSanPhamService.GetDhIdByProductCode(productCode);
        //    var productivity = await _eGmfContext.SoLuongMayRa(dhId, chuyen.IdChuyenOmm ?? 0, date);

        //    var assignments = await _assignmentService.GetAssignments();
        //    assignments = assignments.Where(x => x.MaSanPham == productCode && x.MaChuyen == lineCode && x.Date.Date == date.Date).ToList();
        //    //if (productivity != 0 && assignments != null)
        //    //{
        //    //    assignments = assignments.Where(x => x.TongMayRa != productivity).ToList();
        //        foreach (var assignment in assignments)
        //        {
        //            assignment.TongMayRa = productivity;

        //            var tg = await _assignmentService.GetAssignmentNotDefault(assignment.MaChuyen ?? -1, assignment.TenTram, assignment.MaSanPham, assignment.MaCongDoan, assignment.Date.Date);

        //            if (assignment.IsDefault)
        //            {
        //                assignment.SanLuongCaNhan = productivity - tg;
        //            }
        //            else
        //            {
        //                var asm = await _assignmentService.GetAssignmentIsDefault(assignment.MaChuyen ?? -1, assignment.TenTram, assignment.MaSanPham, assignment.MaCongDoan, assignment.Date.Date);
        //                assignment.SanLuongCaNhan = assignment.TachGhep;
        //                asm.SanLuongCaNhan = productivity - tg;
        //                _assignmentService.Update(asm);
        //            }
                    
        //        }
        //        _assignmentService.UpdateRange(assignments);
        //    //}
        //    if (await _userService.SaveAllChange())
        //    {
        //        _responseDto.Message = "Cập nhật tổng may ra và sản lượng cá nhân";
        //        return Ok(_responseDto);
        //    }

        //    return NoContent();
        //}

        [Authorize]
        [HttpGet("working-time")]
        public async Task<IActionResult> WorkingTime()
        {
            var user = await _userService.GetUserById(User.GetUserId());
            if (user == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "User not found";
                return NotFound(_responseDto);
            }
            var mainTime = await _assignmentService.GetUserWorkTime(user.Code!, false);
            _responseDto.Result = mainTime;
            return Ok(_responseDto);
        }

        //[Authorize(Policy = "LeaderPolicy")]
        [HttpPost("promulgate")]
        public async Task<IActionResult> Promulgate([FromBody] PromulgateDto promulgateDto)
        {
            await Semaphore.WaitAsync();
            try
            {
                var soDoChuyen = await _nvSoDoChuyenService.Get(promulgateDto.SoDoChuyen);
                var nvSoDoChuyenTrams = await _nvSoDoChuyenTramService.GetAll(promulgateDto.SoDoChuyen);
                var thoiGianCheTao = soDoChuyen.QuiTrinhNavigation!.ThoiGianCheTao ?? 0;
                if (nvSoDoChuyenTrams.Count() == 0)
                {
                    _responseDto.IsSuccess = false;
                    _responseDto.Message = "Không có trạm nào trong sơ đồ chuyền";
                    return BadRequest(_responseDto);
                }
                var date = promulgateDto.Ngay ?? DateTime.Now;
                if (date.DayOfWeek == DayOfWeek.Sunday)
                {
                    _responseDto.IsSuccess = false;
                    _responseDto.Message = $"{date} là Chủ nhật";
                    return BadRequest(_responseDto);
                }
                var productCode = soDoChuyen.QuiTrinhNavigation!.SanPhamNavigation!.MaSanPham!;
                var lineCode = soDoChuyen.ChuyenNavigation!.MaChuyen ?? 0;
                if (await _assignmentService.CheckAssignmentsForTheDay(lineCode, productCode, date))
                {
                    _responseDto.IsSuccess = false;
                    _responseDto.Message = $"Sản phẩm này đã được ban hành ngày {date}";
                    return BadRequest(_responseDto);
                }
                List<Assignment> assignments = new List<Assignment>();
                string warning = "";
                foreach (var nvSoDoChuyenTram in nvSoDoChuyenTrams)
                {
                    if (nvSoDoChuyenTram.IsChon != true)
                    {
                        continue;
                    }
                    if (nvSoDoChuyenTram.NvSoDoChuyenTramCongDoans.Count == 0 || nvSoDoChuyenTram.NvSoDoChuyenTramLaoDongs.Count == 0)
                    {
                        var congDoan = nvSoDoChuyenTram.NvSoDoChuyenTramCongDoans.Count == 0 ? "chưa có công đoạn" : "__";
                        var laoDong = nvSoDoChuyenTram.NvSoDoChuyenTramLaoDongs.Count == 0 ? "chưa có lao động" : "__";
                        warning += $"{nvSoDoChuyenTram.TenTram}: {congDoan} | {laoDong}\n";
                        continue;
                    }
                    foreach (var congDoan in nvSoDoChuyenTram.NvSoDoChuyenTramCongDoans)
                    {
                        foreach (var laoDong in nvSoDoChuyenTram.NvSoDoChuyenTramLaoDongs)
                        {
                            var st = laoDong.LaoDongNavigation!.SoThe;
                            if (!await _userService.CheckUserByCode(st!))
                            {
                                var registrationTask = await _authService.Register(new RegistrationRequestDto
                                {
                                    Email = st + "@gmail.com",
                                    Code = st,
                                    FullName = laoDong.LaoDongNavigation.HoTen,
                                    AvatarUrl = $"http://113.161.232.169:8886/mmimages/laodong/{st}.jpg",
                                    Password = "Pa$$w0rd",
                                    ConfirmPassword = "Pa$$w0rd"
                                });
                            }
                            var qtcnct = await _nvQuiTrinhCongNgheChiTietService.GetQuiTrinh(congDoan.QuiTrinhChiTiet.ToString()!);
                            if (qtcnct == null) continue;
                            var stt = qtcnct.Stt;
                            var mota = _nvQuiTrinhCongNgheChiTietService.GetDescription(qtcnct);
                            var vangTre = await _hrNhanVienChamCongHangNgayService.GetAsync(st, DateOnly.FromDateTime(date));
                            assignments.Add(new Assignment
                            {
                                Stt = stt ?? -100,
                                ThuocChuyen = await GetLineCode(st, date.Date),
                                SdcId = nvSoDoChuyenTram.SoDoChuyen.ToString(),
                                SdcTCdId = congDoan.Oid.ToString(),
                                MaSanPham = productCode,
                                SoPhieu = nvSoDoChuyenTram.SoDoChuyenNavigation!.SoPhieu!,
                                MaChuyen = lineCode,
                                TenTram = nvSoDoChuyenTram.TenTram!,
                                MaCongDoan = congDoan.CongDoanChuanNavigation!.MaCongDoan!,
                                TenCongDoan = $"{congDoan.CongDoanChuanNavigation!.TenCongDoan} {mota}",
                                CapBac = congDoan.CongDoanChuanNavigation!.CapBacCongDoan ?? -100,
                                SoThe = st!,
                                ThoiGian = congDoan.ThoiGian,
                                ThoiGianSauTach = congDoan.ThoiGian,
                                //DinhMucSL = await _baoCaoNangSuatNgayService.GetTarget(nvSoDoChuyenTram.SoDoChuyenNavigation.ChuyenNavigation!.MaChuyen, DateTime.Now),
                                //SanLuongSauTach = await _baoCaoNangSuatNgayService.GetTarget(nvSoDoChuyenTram.SoDoChuyenNavigation.ChuyenNavigation!.MaChuyen, DateTime.Now)
                                StartTime = date.Date.AddHours(7).AddMinutes(30),
                                EndTime = date.DayOfWeek == DayOfWeek.Saturday ? date.Date.AddHours(16).AddMinutes(30) : date.Date.AddHours(18).AddMinutes(30),
                                Date = date.Date,
                                IsConfirm = true,
                                LeaveCode = vangTre == null ? null : vangTre.LeaveCode,
                                TonChuDong = congDoan.TonChuDong,
                                TonToiDa = congDoan.TonToiDa,
                            });

                        }
                    }
                }
                if (assignments.Count == 0)
                {
                    _responseDto.IsSuccess = false;
                    _responseDto.Message = warning;
                    return BadRequest(_responseDto);
                }
                _assignmentService.AddRange(assignments);
                
                if (!await _additionalOutputService.CheckAdditionalOutput(productCode, lineCode, date))
                {
                    _additionalOutputService.Add(new AdditionalOutput
                    {
                        ProductCode = productCode,
                        LineCode = lineCode,
                        Date = date,
                        Quantity = 0,
                        SAM = thoiGianCheTao,
                        QuiTrinhCongNgheId = soDoChuyen.QuiTrinh.ToString(),
                        //soDoChuyen.QuiTrinhNavigation.ThoiGianCheTao != null ? (int)soDoChuyen.QuiTrinhNavigation.ThoiGianCheTao : 0,
                    });
                }

                //_logService.Add(new Log
                //{
                //    UserId = User.GetUserId(),
                //    ActivityLog = $"{User.GetUsername()} ban hành sơ đồ chuyền {nvSoDoChuyenTrams.First().SoDoChuyenNavigation!.SoPhieu} cho ngày {date}",
                //    CreatedAt = DateTime.Now
                //});

                if (await _userService.SaveAllChange())
                {
                    _responseDto.Message = "Promulgate successful";
                    return Ok(_responseDto);
                }

                _responseDto.IsSuccess = false;
                _responseDto.Message = "Error when promulgate";
                return BadRequest(_responseDto);
            }
            finally
            {
                Semaphore.Release();
            }
        }

        [HttpPost("promulgate2")]
        public async Task<IActionResult> Promulgate2([FromBody] PromulgateDto promulgateDto)
        {

            var soDoChuyen = await _nvSoDoChuyenService.Get(promulgateDto.SoDoChuyen);
            var nvSoDoChuyenTrams = await _nvSoDoChuyenTramService.GetAll(promulgateDto.SoDoChuyen);

            if (nvSoDoChuyenTrams.Count() == 0)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Không có trạm nào trong sơ đồ chuyền";
                return BadRequest(_responseDto);
            }
            var date = promulgateDto.Ngay ?? DateTime.Now;
            if (date.DayOfWeek == DayOfWeek.Sunday)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = $"{date} là Chủ nhật";
                return BadRequest(_responseDto);
            }
            var productCode = soDoChuyen.QuiTrinhNavigation!.SanPhamNavigation!.MaSanPham!;
            var lineCode = soDoChuyen.ChuyenNavigation!.MaChuyen ?? 0;
            if (await _assignmentService.CheckAssignmentsForTheDay(lineCode, productCode, date))
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = $"Sản phẩm này đã được ban hành ngày {date}";
                return BadRequest(_responseDto);
            }
            List<Assignment> assignments = new List<Assignment>();
            string warning = "";
            foreach (var nvSoDoChuyenTram in nvSoDoChuyenTrams)
            {
                if (nvSoDoChuyenTram.IsChon != true)
                {
                    continue;
                }
                if (nvSoDoChuyenTram.NvSoDoChuyenTramCongDoans.Count == 0 || nvSoDoChuyenTram.NvSoDoChuyenTramLaoDongs.Count == 0)
                {
                    var congDoan = nvSoDoChuyenTram.NvSoDoChuyenTramCongDoans.Count == 0 ? "chưa có công đoạn" : "__";
                    var laoDong = nvSoDoChuyenTram.NvSoDoChuyenTramLaoDongs.Count == 0 ? "chưa có lao động" : "__";
                    warning += $"{nvSoDoChuyenTram.TenTram}: {congDoan} | {laoDong}\n";
                    continue;
                }
                foreach (var congDoan in nvSoDoChuyenTram.NvSoDoChuyenTramCongDoans)
                {
                    foreach (var laoDong in nvSoDoChuyenTram.NvSoDoChuyenTramLaoDongs)
                    {
                        var st = laoDong.LaoDongNavigation!.SoThe;
                        if (!await _userService.CheckUserByCode(st!))
                        {
                            var registrationTask = await _authService.Register(new RegistrationRequestDto
                            {
                                Email = st + "@gmail.com",
                                Code = st,
                                FullName = laoDong.LaoDongNavigation.HoTen,
                                AvatarUrl = $"http://113.161.232.169:8886/mmimages/laodong/{st}.jpg",
                                Password = "Pa$$w0rd",
                                ConfirmPassword = "Pa$$w0rd"
                            });
                        }
                        var stt = await _nvQuiTrinhCongNgheChiTietService.GetSTTQuiTrinh(congDoan.QuiTrinhChiTiet.ToString()!);
                        var vangTre = await _hrNhanVienChamCongHangNgayService.GetAsync(st, DateOnly.FromDateTime(date));
                        assignments.Add(new Assignment
                        {
                            Stt = stt,
                            ThuocChuyen = await GetLineCode(st, date.Date),
                            SdcId = nvSoDoChuyenTram.SoDoChuyen.ToString(),
                            SdcTCdId = congDoan.Oid.ToString(),
                            MaSanPham = productCode,
                            SoPhieu = nvSoDoChuyenTram.SoDoChuyenNavigation!.SoPhieu!,
                            MaChuyen = lineCode,
                            TenTram = nvSoDoChuyenTram.TenTram!,
                            MaCongDoan = congDoan.CongDoanChuanNavigation!.MaCongDoan!,
                            TenCongDoan = congDoan.CongDoanChuanNavigation!.TenCongDoan,
                            CapBac = congDoan.CongDoanChuanNavigation!.CapBacCongDoan ?? -100,
                            SoThe = st!,
                            ThoiGian = congDoan.ThoiGian,
                            ThoiGianSauTach = congDoan.ThoiGian,
                            //DinhMucSL = await _baoCaoNangSuatNgayService.GetTarget(nvSoDoChuyenTram.SoDoChuyenNavigation.ChuyenNavigation!.MaChuyen, DateTime.Now),
                            //SanLuongSauTach = await _baoCaoNangSuatNgayService.GetTarget(nvSoDoChuyenTram.SoDoChuyenNavigation.ChuyenNavigation!.MaChuyen, DateTime.Now)
                            StartTime = date.Date.AddHours(7).AddMinutes(30),
                            EndTime = date.DayOfWeek == DayOfWeek.Saturday ? date.Date.AddHours(16).AddMinutes(30) : date.Date.AddHours(18).AddMinutes(30),
                            Date = date.Date,
                            IsConfirm = true,
                            LeaveCode = vangTre == null ? null : vangTre.LeaveCode,
                            TonChuDong = congDoan.TonChuDong,
                            TonToiDa = congDoan.TonToiDa,
                        });

                    }
                }
            }
            if (assignments.Count == 0)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = warning;
                return BadRequest(_responseDto);
            }
            _assignmentService.AddRange(assignments);

            if (!await _additionalOutputService.CheckAdditionalOutput(productCode, lineCode, date))
            {
                _additionalOutputService.Add(new AdditionalOutput
                {
                    ProductCode = productCode,
                    LineCode = lineCode,
                    Date = date,
                    Quantity = 0
                });
            }

            //_logService.Add(new Log
            //{
            //    UserId = User.GetUserId(),
            //    ActivityLog = $"{User.GetUsername()} ban hành sơ đồ chuyền {nvSoDoChuyenTrams.First().SoDoChuyenNavigation!.SoPhieu} cho ngày {date}",
            //    CreatedAt = DateTime.Now
            //});

            if (await _userService.SaveAllChange())
            {
                _responseDto.Message = "Promulgate successful";
                return Ok(_responseDto);
            }

            _responseDto.IsSuccess = false;
            _responseDto.Message = "Error when promulgate";
            return BadRequest(_responseDto);
        }

        [Authorize(Policy = "LeaderPolicy")]
        [HttpPost("copy-date")]
        public async Task<IActionResult> CopyDate([FromBody]CopyAssignmentDto copyAssignmentDto)
        {
            if(await _assignmentService.CheckAssignmentsForTheDay(copyAssignmentDto.LineCode, copyAssignmentDto.ProductCode, copyAssignmentDto.IssueDate))
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = $"Đã có mã hàng {copyAssignmentDto.ProductCode} cho ngày {copyAssignmentDto.IssueDate.ToShortDateString()}";
                return BadRequest(_responseDto);
            }
            var additionalOutput = await _additionalOutputService.GetAdditionalOutput(copyAssignmentDto.ProductCode, copyAssignmentDto.LineCode, copyAssignmentDto.CopyDate);
            var assignments = await _assignmentService.GetAssignments(copyAssignmentDto.LineCode, copyAssignmentDto.ProductCode, copyAssignmentDto.CopyDate);
            foreach (var assignment in assignments)
            {
                _assignmentService.Add(new Assignment()
                {
                    Stt = assignment.Stt,
                    ThuocChuyen = await GetLineCode(assignment.SoThe, copyAssignmentDto.IssueDate),
                    SdcId = assignment.SdcId,
                    SdcTCdId = assignment.SdcTCdId,
                    MaSanPham = assignment.MaSanPham,
                    SoPhieu = assignment.SoPhieu,
                    MaChuyen = assignment.MaChuyen,
                    TenTram = assignment.TenTram,
                    MaCongDoan = assignment.MaCongDoan,
                    TenCongDoan=assignment.TenCongDoan,
                    CapBac = assignment.CapBac,
                    SoThe=assignment.SoThe,
                    ThoiGian = assignment.ThoiGian,
                    ThoiGianSauTach = assignment.ThoiGianSauTach,
                    StartTime = copyAssignmentDto.IssueDate.Date.AddHours(7).AddMinutes(30),
                    EndTime = copyAssignmentDto.IssueDate.DayOfWeek == DayOfWeek.Saturday ? copyAssignmentDto.IssueDate.Date.AddHours(16).AddMinutes(30) : copyAssignmentDto.IssueDate.Date.AddHours(18).AddMinutes(30),
                    Date = copyAssignmentDto.IssueDate.Date,
                    IsConfirm = assignment.IsConfirm,
                    IsDefault = assignment.IsDefault,
                    TonChuDong = assignment.TonChuDong,
                    TonToiDa = assignment.TonToiDa,
                });
            }
            if (!await _additionalOutputService.CheckAdditionalOutput(copyAssignmentDto.ProductCode, copyAssignmentDto.LineCode, copyAssignmentDto.IssueDate))
            {
                _additionalOutputService.Add(new AdditionalOutput
                {
                    ProductCode = copyAssignmentDto.ProductCode,
                    LineCode = copyAssignmentDto.LineCode,
                    Date = copyAssignmentDto.IssueDate,
                    Quantity = 0,
                    QuiTrinhCongNgheId = additionalOutput != null ? additionalOutput.QuiTrinhCongNgheId : null,
                    SAM = additionalOutput != null ? additionalOutput.SAM : 0,
                });
            }
            if (!await _lineDiagramScheduleService.CheckLineDiagramSchedule(copyAssignmentDto.LineCode, copyAssignmentDto.ProductCode, copyAssignmentDto.IssueDate))
            {
                _lineDiagramScheduleService.Add(new LineDiagramSchedule
                {
                    LineCode = copyAssignmentDto.LineCode,
                    ProductCode = copyAssignmentDto.ProductCode,
                    StartTime = copyAssignmentDto.IssueDate.AddHours(7).AddMinutes(30),
                    EndTime = copyAssignmentDto.IssueDate.AddHours(17).AddMinutes(30),
                    Date = copyAssignmentDto.IssueDate
                });
            }
            _logService.Add(new Log
            {
                UserId = User.GetUserId(),
                ActivityLog = $"{User.GetUsername()} sao chép số phiếu {assignments.Select(x=>x.SoPhieu).FirstOrDefault()}, chuyền {assignments.Select(x => x.MaChuyen).FirstOrDefault()} của ngày {copyAssignmentDto.CopyDate.ToShortDateString()} cho ngày {copyAssignmentDto.IssueDate.ToShortDateString()}",
                CreatedAt = DateTime.Now
            });
            if (await _userService.SaveAllChange())
            {
                _responseDto.Message = "sao chép thành công";
                return Ok(_responseDto);
            }

            _responseDto.IsSuccess = false;
            _responseDto.Message = "Lỗi trong quá trình sao chép";
            return BadRequest(_responseDto);
        }

        //[HttpPut("update-line-code/{lineCode}/{productCode}/{date}")]
        //public async Task<IActionResult> UpdateLineCode(int lineCode, string productCode, DateTime date)
        //{
        //    var assignments = await _assignmentService.GetAssignments(lineCode, productCode, date);
        //    foreach (var assignment in assignments)
        //    {
        //        assignment.ThuocChuyen = await GetLineCode(assignment.SoThe, date);
        //        _assignmentService.Update(assignment);
        //    }
        //    if(await _userService.SaveAllChange())
        //    {
        //        _responseDto.Message = "Cập nhật thành công";
        //        return Ok(_responseDto);
        //    }

        //    _responseDto.Message = "Không có thay đổi";
        //    return Ok(_responseDto);
        //}

        [HttpGet("check-the-validity-of-the-line-diagram/{lineDiagramId}")]
        public async Task<IActionResult> CheckTheValidityOfTheLineDiagram(string lineDiagramId)
        {
            var nvSoDoChuyenTrams = await _nvSoDoChuyenTramService.GetByLineDiagramId(lineDiagramId);
            List<object> warning = new List<object>();
            var tasks = new List<Task>();
            foreach (var nvSoDoChuyenTram in nvSoDoChuyenTrams)
            {
                tasks.Add(Task.Run(async () =>
                {
                    if (nvSoDoChuyenTram.IsChon == true)
                    {
                        var tramCongDoan = await _nvSoDoChuyenTramCongDoanService.GetByStationId(nvSoDoChuyenTram.Oid.ToString());
                        var tramLaoDong = await _nvSoDoChuyenTramLaoDongService.GetByStationId(nvSoDoChuyenTram.Oid.ToString());

                        if (tramCongDoan.Count == 0 || tramLaoDong.Count == 0)
                        {
                            var congDoan = tramCongDoan.Count == 0 ? "chưa có công đoạn" : "__";
                            var laoDong = tramLaoDong.Count == 0 ? "chưa có lao động" : "__";
                            warning.Add(new
                            {
                                station = nvSoDoChuyenTram.TenTram,
                                err = $"{congDoan} | {laoDong}"
                            });
                        }
                    }
                }));
            }

            await Task.WhenAll(tasks);

            if (warning.Count == 0)
            {
                _responseDto.IsSuccess = true;
                _responseDto.Message = "Sơ đồ chuyền hợp lệ";
                return Ok(_responseDto);
            }

            _responseDto.IsSuccess = false;
            _responseDto.Result = new
            {
                warning
            };
            _responseDto.Message = "Sơ đồ chuyền không hợp lệ";
            return BadRequest(_responseDto);
        }

        [Authorize(Policy = "LeaderPolicy")]
        [HttpPut("mid-day-substitution/{soPhieu}/{tenTram}/{soThe}")]
        public async Task<IActionResult> Substitution(string soPhieu, string tenTram, string soThe, [FromBody] DateTime dateTime)
        {
            var assignments = await _assignmentService.GetAssignmentByTram(soPhieu, tenTram, dateTime);
            var user = await _userService.GetUserByCode(soThe);
            var currentUser = await _userService.GetUserByCode(assignments.First().SoThe);

            if (assignments == null || user == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Assignment or user not found";
                return NotFound(_responseDto);
            }

            if (await _additionalOutputService.CheckIsComfirm(assignments.First().MaSanPham, assignments.First().MaChuyen ?? 0, assignments.First().Date.Date))
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Bảng đã khóa";
                return BadRequest(_responseDto);
            }
            
            if (user.Code == assignments.First().SoThe)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Same users";
                return BadRequest(_responseDto);
            }

            if (dateTime.TimeOfDay <= new TimeSpan(7, 30, 0))
            {
                foreach (var assignment in assignments)
                {
                    assignment.SoThe = soThe;
                    assignment.LeaveCode = null;
                    assignment.ThuocChuyen = await GetLineCode(soThe, assignment.Date);
                    _assignmentService.Update(assignment);
                }
            }
            else
            {
                foreach (var assignment in assignments)
                {
                    assignment.EndTime = dateTime;
                    _assignmentService.Update(assignment);

                    _assignmentService.Add(new Assignment
                    {
                        Stt = assignment.Stt,
                        ThuocChuyen = await GetLineCode(soThe, assignment.Date),
                        SdcId = assignment.SdcId,
                        SoPhieu = soPhieu,
                        MaChuyen = assignment.MaChuyen,
                        TenTram = tenTram,
                        MaCongDoan = assignment.MaCongDoan,
                        TenCongDoan = assignment.TenCongDoan,
                        CapBac = assignment.CapBac,
                        MaSanPham = assignment.MaSanPham,
                        SoThe = soThe,
                        ThoiGian = assignment.ThoiGian,
                        ThoiGianSauTach = assignment.ThoiGian,
                        DinhMucSL = assignment.DinhMucSL,
                        SanLuongSauTach = assignment.SanLuongSauTach,
                        StartTime = dateTime,
                        EndTime = assignment.EndTime,
                        IsDefault = false,
                        Date = assignment.Date,
                        IsConfirm = false,
                        LeaveCode = null,
                        TonChuDong = assignment.TonChuDong,
                        TonToiDa = assignment.TonToiDa,
                    });
                }

            }

            _logService.Add(new Log
            {
                UserId = User.GetUserId(),
                ActivityLog = $"{User.GetUsername()} thay {currentUser.FullName} thành {user.FullName} của trạm {tenTram} chuyền {assignments.First().MaChuyen}",
                CreatedAt = DateTime.Now
            });

            if (await _userService.SaveAllChange())
            {
                _responseDto.Message = "Update successful";
                return Ok(_responseDto);
            }

            _responseDto.IsSuccess = false;
            _responseDto.Message = "Error during update";
            return BadRequest(_responseDto);
        }

        //[Authorize(Policy = "LeaderPolicy")]
        //[HttpPut("split-process")]
        //public async Task<IActionResult> SplitProcess([FromBody] SplitProcessRequestDto splitProcessRequestDto)
        //{
        //    var assignment = await _assignmentService.GetAssignmentById(splitProcessRequestDto.AssignmentId);
        //    var user = await _userService.GetUserByCode(splitProcessRequestDto.SoThe);
        //    var currentUser = await _userService.GetUserByCode(assignment.SoThe);

        //    if(assignment == null || user == null)
        //    {
        //        _responseDto.IsSuccess = false;
        //        _responseDto.Message = "Assignment or user not found";
        //        return NotFound(_responseDto);
        //    }

        //    if (user.Code == assignment.SoThe)
        //    {
        //        _responseDto.IsSuccess = false;
        //        _responseDto.Message = "Same users";
        //        return BadRequest(_responseDto);
        //    }

        //    if(assignment.ThoiGianSauTach < splitProcessRequestDto.SoGiayTach)
        //    {
        //        _responseDto.IsSuccess = false;
        //        _responseDto.Message = $"Số giây tách ko được lớn hơn {assignment.ThoiGianSauTach}";
        //        return BadRequest(_responseDto);
        //    }
        //    assignment.ThoiGianSauTach = assignment.ThoiGianSauTach - splitProcessRequestDto.SoGiayTach;
        //    _assignmentService.Update(assignment);
        //    _assignmentService.Add(new Assignment
        //    {
        //        SdcId = assignment.SdcId,
        //        SoPhieu = assignment.SoPhieu,
        //        MaChuyen = assignment.MaChuyen,
        //        TenTram = assignment.TenTram,
        //        MaCongDoan = assignment.MaCongDoan,
        //        MaSanPham = assignment.MaSanPham,
        //        SoThe = splitProcessRequestDto.SoThe,
        //        ThoiGian = assignment.ThoiGian,
        //        ThoiGianSauTach = splitProcessRequestDto.SoGiayTach,
        //        DinhMucSL = assignment.DinhMucSL,
        //        SanLuongSauTach = assignment.SanLuongSauTach,
        //        StartTime = splitProcessRequestDto.Time,
        //        IsDefault = false,
        //    });

        //    _logService.Add(new Log
        //    {
        //        UserId = User.GetUserId(),
        //        ActivityLog = $"{User.GetUsername()} tách công đoạn {assignment.MaCongDoan} của trạm {assignment.TenTram} chuyền {assignment.MaChuyen} cho {user.FullName}",
        //        CreatedAt = DateTime.Now
        //    });

        //    if (await _userService.SaveAllChange())
        //    {
        //        _responseDto.Message = "Split process successful";
        //        return Ok(_responseDto);
        //    }

        //    _responseDto.IsSuccess = false;
        //    _responseDto.Message = "Error when split process";
        //    return BadRequest(_responseDto);
        //}

        [Authorize(Policy = "LeaderPolicy")]
        [HttpPut("split-process-by-productivity")]
        public async Task<IActionResult> SplitProcessByProductivity([FromBody] SplitProcessByProductivityRequestDto splitProcessByProductivityRequestDto)
        {
            var assignment = await _assignmentService.GetAssignmentById(splitProcessByProductivityRequestDto.AssignmentId);
            var user = await _userService.GetUserByCode(splitProcessByProductivityRequestDto.SoThe);

            var thuocChuyen = await GetLineCode(user.Code!, assignment.Date);
            if (thuocChuyen != assignment.MaChuyen)
            {   
                var startTime = await _employeeScanService.GetMinCheckInByUserAndDate(user.Code!, assignment.MaChuyen.Value, assignment.Date);
                if (startTime != null && splitProcessByProductivityRequestDto.DateTime != null)
                {
                    splitProcessByProductivityRequestDto.DateTime = startTime.CheckIn;
                }
            }
            else
            {
                splitProcessByProductivityRequestDto.DateTime = assignment.StartTime;
            }

            var currentUser = await _userService.GetUserByCode(assignment.SoThe);
            if (assignment == null || user == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Assignment or user not found";
                return NotFound(_responseDto);
            }

            if (await _additionalOutputService.CheckIsComfirm(assignment.MaSanPham, assignment.MaChuyen ?? 0, assignment.Date.Date))
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Bảng đã khóa";
                return BadRequest(_responseDto);
            }

            if (user.Code == assignment.SoThe)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Same users";
                return BadRequest(_responseDto);
            }

            if (assignment.SanLuongSauTach < splitProcessByProductivityRequestDto.SanLuongTach)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = $"Số sản lượng ko được lớn hơn {assignment.SanLuongSauTach}";
                return BadRequest(_responseDto);
            }
            assignment.SanLuongSauTach = assignment.SanLuongSauTach - splitProcessByProductivityRequestDto.SanLuongTach;
            _assignmentService.Update(assignment);
            var newAssignment = new Assignment
            {
                Stt = assignment.Stt,
                ThuocChuyen = await GetLineCode(user.Code!, assignment.Date),
                SdcId = assignment.SdcId,
                SoPhieu = assignment.SoPhieu,
                MaChuyen = assignment.MaChuyen,
                TenTram = assignment.TenTram,
                MaCongDoan = assignment.MaCongDoan,
                TenCongDoan = assignment.TenCongDoan,
                CapBac = assignment.CapBac,
                MaSanPham = assignment.MaSanPham,
                SoThe = splitProcessByProductivityRequestDto.SoThe,
                ThoiGian = assignment.ThoiGian,
                ThoiGianSauTach = assignment.ThoiGian,
                DinhMucSL = assignment.DinhMucSL,
                SanLuongSauTach = splitProcessByProductivityRequestDto.SanLuongTach,
                StartTime = splitProcessByProductivityRequestDto.DateTime ?? DateTime.MinValue,
                EndTime = assignment.EndTime,
                IsDefault = false,
                Date = assignment.Date,
                IsConfirm = false,
                LeaveCode = null,
                TonChuDong = assignment.TonChuDong,
                TonToiDa = assignment.TonToiDa,
            };
            _assignmentService.Add(newAssignment);

            _logService.Add(new Log
            {
                UserId = User.GetUserId(),
                ActivityLog = $"{User.GetUsername()} tách công đoạn {assignment.MaCongDoan} của trạm {assignment.TenTram} chuyền {assignment.MaChuyen} cho {user.FullName}",
                CreatedAt = DateTime.Now
            });

            if (await _userService.SaveAllChange())
            {
                _responseDto.Result = _mapper.Map<AssignmentDto>(newAssignment);
                _responseDto.Message = "Split process successful";
                return Ok(_responseDto);
            }

            _responseDto.IsSuccess = false;
            _responseDto.Message = "Error when split process";
            return BadRequest(_responseDto);
        }

        [Authorize(Policy = "LeaderPolicy")]
        [HttpPut("substitute-according-to-assignment")]
        public async Task<IActionResult> SubstituteAccordingToAssignment([FromBody] SATADto sATADto)
        {
            var assignment = await _assignmentService.GetAssignmentById(sATADto.AssignmentId);
            var user = await _userService.GetUserByCode(sATADto.SoThe);
            var currentUser = await _userService.GetUserByCode(assignment.SoThe);

            if (assignment == null || user == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Assignment or user not found";
                return NotFound(_responseDto);
            }

            if (await _additionalOutputService.CheckIsComfirm(assignment.MaSanPham, assignment.MaChuyen ?? 0, assignment.Date.Date))
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Bảng đã khóa";
                return BadRequest(_responseDto);
            }

            if (sATADto.SoThe == assignment.SoThe)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Same users";
                return BadRequest(_responseDto);
            }

            if (sATADto.Time.TimeOfDay <= new TimeSpan(7, 30, 0))
            {
                assignment.SoThe = sATADto.SoThe;
                assignment.ThuocChuyen = await GetLineCode(sATADto.SoThe, assignment.Date);
                assignment.LeaveCode = null;
                _assignmentService.Update(assignment);
            }
            else
            {
                _assignmentService.Add(new Assignment
                {
                    Stt = assignment.Stt,
                    ThuocChuyen = await GetLineCode(sATADto.SoThe, assignment.Date),
                    SdcId = assignment.SdcId,
                    SoPhieu = assignment.SoPhieu,
                    MaChuyen = assignment.MaChuyen,
                    TenTram = assignment.TenTram,
                    MaCongDoan = assignment.MaCongDoan,
                    MaSanPham = assignment.MaSanPham,
                    TenCongDoan = assignment.TenCongDoan,
                    CapBac = assignment.CapBac,
                    SoThe = sATADto.SoThe,
                    ThoiGian = assignment.ThoiGian,
                    ThoiGianSauTach = assignment.ThoiGian,
                    DinhMucSL = assignment.DinhMucSL,
                    SanLuongSauTach = assignment.SanLuongSauTach,
                    StartTime = sATADto.Time,
                    EndTime = assignment.EndTime,
                    IsDefault = false,
                    Date = assignment.Date,
                    IsConfirm = false,
                    LeaveCode = null,
                    TonChuDong = assignment.TonChuDong,
                    TonToiDa = assignment.TonToiDa,
                });
                assignment.EndTime = sATADto.Time;
                _assignmentService.Update(assignment);
            }

            _logService.Add(new Log
            {
                UserId = User.GetUserId(),
                ActivityLog = $"{User.GetUsername()} đổi {currentUser.FullName} thành {user.FullName} cho công đoạn {assignment.MaCongDoan} của trạm {assignment.TenTram} chuyền {assignment.MaChuyen}",
                CreatedAt = DateTime.Now
            });

            if (await _userService.SaveAllChange())
            {
                _responseDto.Message = "Replace successful";
                return Ok(_responseDto);
            }

            _responseDto.IsSuccess = false;
            _responseDto.Message = "Error when replace";
            return BadRequest(_responseDto);
        }

        [Authorize(Policy = "LeaderPolicy")]
        [HttpPut("edit-productivity/{assignmentId}/{quantity}")]
        public async Task<IActionResult> EditProductivity(long assignmentId, int quantity, [FromQuery] DateTime? dateTime)
        {
            var assignment = await _assignmentService.GetAssignmentById(assignmentId);
            var user = await _userService.GetUserByCode(assignment.SoThe);
            var productivity = await _baoCaoNangSuatNgayService.GetProductivity(assignment.MaChuyen, assignment.StartTime.Date);
            if (assignment == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Assignment not found";
                return NotFound(_responseDto);
            }

            if (await _additionalOutputService.CheckIsComfirm(assignment.MaSanPham, assignment.MaChuyen ?? 0, assignment.Date.Date))
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Bảng đã khóa";
                return BadRequest(_responseDto);
            }

            assignment.TachGhep = quantity;
            if (assignment.IsDefault)
            {
                assignment.SanLuongCaNhan = productivity - assignment.TachGhep;
            }
            else
            {
                assignment.SanLuongCaNhan = assignment.TachGhep;
            }

            _assignmentService.Update(assignment);

            _logService.Add(new Log
            {
                UserId = User.GetUserId(),
                ActivityLog = $"{User.GetUsername()} chỉnh năng suất của {user.FullName} ở công đoan {assignment.MaCongDoan} của trạm {assignment.TenTram} chuyền {assignment.MaChuyen} thành {quantity}",
                CreatedAt = DateTime.Now
            });

            if (await _userService.SaveAllChange())
            {
                _responseDto.Message = "Update successful";
                return Ok(_responseDto);
            }

            _responseDto.IsSuccess = false;
            _responseDto.Message = "Error when update";
            return BadRequest(_responseDto);
        }

        [Authorize]
        [HttpGet("productivity")]
        public async Task<IActionResult> GetProductivityByUser([FromQuery] FilterByMonthYearParams filterByMonthYearParams)
        {
            var user = await _userService.GetUserById(User.GetUserId());
            var assignments = await _assignmentService.GetAssignmentByUser(user.Code!);
            if (assignments.Count <= 0)
            {
                return NoContent();
            }

            if (filterByMonthYearParams.Year < 1 || filterByMonthYearParams.Month < 1 || filterByMonthYearParams.Month > 12)
            {
                return BadRequest("Invalid year or month.");
            }

            var data = assignments
                .Where(x =>
                x.StartTime.Month == filterByMonthYearParams.Month
                && x.StartTime.Year == filterByMonthYearParams.Year)
                .GroupBy(x => x.Date.Date)
                .Select(g => new
                {
                    Date = g.Key,
                    TotalValue = g.Sum(x => x.SanLuongCaNhan)
                })
                .ToList();

            int nangSuat = 0;
            foreach (var item in data)
            {
                nangSuat += item.TotalValue;
            }

            _responseDto.Result = new
            {
                ns = nangSuat,
                nsBinhQuan = (double)nangSuat / data.Count()
            };

            return Ok(_responseDto);
        }

        [Authorize]
        [HttpGet("productivity-by-day")]
        public async Task<IActionResult> GetProductivityUserByDay([FromQuery] FilterByMonthYearParams filterByMonthYearParams)
        {
            var user = await _userService.GetUserById(User.GetUserId());
            var assignments = await _assignmentService.GetAssignmentByUser(user.Code!);
            if (filterByMonthYearParams.Year < 1 || filterByMonthYearParams.Month < 1 || filterByMonthYearParams.Month > 12)
            {
                return BadRequest("Invalid year or month.");
            }

            List<DateTime> daysInMonth;
            if (filterByMonthYearParams.Month == DateTime.Now.Month && filterByMonthYearParams.Year == DateTime.Now.Year)
            {
                daysInMonth = Enumerable.Range(1, DateTime.Now.Day)
                    .Select(day => new DateTime(DateTime.Now.Year, DateTime.Now.Month, day))
                    .ToList();
            }
            else
            {
                daysInMonth = Enumerable.Range(1, DateTime.DaysInMonth(filterByMonthYearParams.Year, filterByMonthYearParams.Month))
                    .Select(day => new DateTime(filterByMonthYearParams.Year, filterByMonthYearParams.Month, day))
                    .ToList();
            }
            var data = assignments
                .Where(x => x.StartTime.Month == filterByMonthYearParams.Month
                && x.StartTime.Year == filterByMonthYearParams.Year)
                .GroupBy(x => x.Date.Date)
                .Select(g => new
                {
                    Date = g.Key,
                    TotalValue = g.Sum(x => x.SanLuongCaNhan)
                })
                .ToList();

            var result = daysInMonth.GroupJoin(
                data,
                day => day,
                d => d.Date,
                (day, d) => new
                {
                    Date = day,
                    TotalValue = d.Select(x => x.TotalValue).DefaultIfEmpty(0).First()
                })
                .ToList();

            _responseDto.Result = result;
            return Ok(_responseDto);
        }

        [Authorize(Policy = "LeaderPolicy")]
        [HttpPost]
        public async Task<IActionResult> Add([FromBody] AssignmentDto assignmentDto)
        {
            var auth = await _userService.GetUserById(User.GetUserId());
            if (!auth.Unlock)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Không có quyền thêm";
                return BadRequest(_responseDto);
            }

            if(await _additionalOutputService.CheckIsComfirm(assignmentDto.MaSanPham, assignmentDto.MaChuyen ?? 0, assignmentDto.Date.Date))
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Bảng đã khóa";
                return BadRequest(_responseDto);
            }
            var user = await _userService.GetUserByCode(assignmentDto.SoThe);
            var cdc = await _congDoanChuanService.GetMaCDByCode(assignmentDto.MaCongDoan);


            if (user == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "User not found";
                return NotFound(_responseDto);
            }

            assignmentDto.Stt = assignmentDto.Stt == null ? -100 : assignmentDto.Stt.Value;
            assignmentDto.ThuocChuyen = await GetLineCode(assignmentDto.SoThe, assignmentDto.Date);
            assignmentDto.TenCongDoan = cdc.TenCongDoan;
            assignmentDto.CapBac = cdc.CapBacCongDoan;
            var newAssignment = _mapper.Map<Assignment>(assignmentDto);
            _assignmentService.Add(newAssignment);
            
            _logService.Add(new Log
            {
                UserId = User.GetUserId(),
                ActivityLog = $"{User.GetUsername()} đã thực hiện hành động thêm công đoạn {cdc.TenCongDoan}, trạm {assignmentDto.TenTram}, số thẻ {assignmentDto.SoThe}, ngày {assignmentDto.Date}, chuyền {assignmentDto.MaChuyen}",
                CreatedAt = DateTime.Now
            });
            if (await _userService.SaveAllChange())
            {
                _responseDto.Result = _mapper.Map<AssignmentDto>(newAssignment);
                _responseDto.Message = "Add successful";
                return Ok(_responseDto);
            }

            _responseDto.IsSuccess = false;
            _responseDto.Message = "Error while adding";
            return BadRequest(_responseDto);
        }

        [Authorize(Policy = "LeaderPolicy")]
        [HttpPut]
        public async Task<IActionResult> Update([FromBody] UpdateAssignmentDto assignmentDto)
        {
            var assignment = await _assignmentService.GetAssignment(assignmentDto.Id);
            if (assignment == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Assignment not found";
                return NotFound(_responseDto);
            }
            var user = await _userService.GetUserByCode(assignment.SoThe);

            if (user == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "User not found";
                return NotFound(_responseDto);
            }
            if (assignment.ThuocChuyen != assignment.MaChuyen)
            {
                assignmentDto.StartTime = assignment.StartTime;
                assignmentDto.EndTime = assignment.EndTime;
            }
            if (assignment.TonChuDong!=null && !assignment.TonChuDong.Value && (assignment.TonToiDa ?? 0) < assignmentDto.BoSung)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Sản lượng bổ sung không được vượt quá tồn tối đa";
                return BadRequest(_responseDto);
            }
            assignmentDto.Stt = assignment.Stt;
            assignmentDto.ThuocChuyen = assignment.ThuocChuyen;
            assignmentDto.CapBac = assignment.CapBac;
            assignmentDto.UpdateTime = DateTime.Now;
            assignmentDto.Date = assignment.Date;
            assignmentDto.IsDefault = assignment.IsDefault;
            assignmentDto.IsConfirm = assignment.IsConfirm;
            _mapper.Map(assignmentDto, assignment);

            if (await _additionalOutputService.CheckIsComfirm(assignment.MaSanPham, assignment.MaChuyen ?? 0, assignment.Date.Date))
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Bảng đã khóa";
                return BadRequest(_responseDto);
            }

            var dhId = await _dmSanPhamService.GetDhIdByProductCode(assignment.MaSanPham);
            var lineCode = assignment.MaChuyen ?? 0;
            var chuyen = await _chuyenService.GetChuyenByCode(lineCode);
            var tongMayRa = await _eGmfContext.SoLuongMayRa(dhId, chuyen.IdChuyenOmm ?? 0, assignment.Date.Date);
            assignment.TongMayRa = tongMayRa;

            var tachGhep = await _assignmentService.GetAssignmentNotDefault(assignment.MaChuyen ?? -1, assignment.TenTram, assignment.MaSanPham, assignment.MaCongDoan, assignment.Date.Date);
            var boSung = await _additionalOutputService.GetAdditionalOutput(assignment.MaSanPham, assignment.MaChuyen ?? 0, assignment.Date);
            var slcn = tongMayRa + boSung.Quantity - tachGhep;
            if (assignment.IsDefault)
            {
                assignment.SanLuongCaNhan = slcn < 0 ? 0 : slcn;
            }
            else
            {
                var asm = await _assignmentService.GetAssignmentIsDefault(assignment.MaChuyen ?? -1, assignment.TenTram, assignment.MaSanPham, assignment.MaCongDoan, assignment.Date.Date);

                assignment.SanLuongCaNhan = assignment.TachGhep;
                if (asm != null)
                {
                    asm.SanLuongCaNhan = slcn < 0 ? 0 : slcn;
                    _assignmentService.Update(asm);
                }
            }

            _assignmentService.Update(assignment);
            _logService.Add(new Log
            {
                UserId = User.GetUserId(),
                ActivityLog = $"{User.GetUsername()} đã thực hiện hành động cập nhật công đoạn {assignment.TenCongDoan}, trạm {assignment.TenTram}, số thẻ {assignment.SoThe}, ngày {assignment.Date}, chuyền {assignment.MaChuyen}",
                CreatedAt = DateTime.Now
            });
            if (await _userService.SaveAllChange())
            {
                _responseDto.Message = "Update successful";
                return Ok(_responseDto);
            }

            _responseDto.IsSuccess = false;
            _responseDto.Message = "Error while updating";
            return BadRequest(_responseDto);
        }

        [Authorize(Policy = "LeaderPolicy")]
        [HttpPut("confirm/{id}/{isConfirm}")]
        public async Task<IActionResult> Confirm(long id, bool isConfirm)
        {
            var assignment = await _assignmentService.GetAssignment(id);
            if (assignment == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Assignment not found";
                return NotFound(_responseDto);
            }
            assignment.IsConfirm = isConfirm;
            _assignmentService.Update(assignment);
            if (await _userService.SaveAllChange())
            {
                _responseDto.IsSuccess = true;
                _responseDto.Message = "Successful";
                return Ok(_responseDto);
            }

            _responseDto.IsSuccess = false;
            _responseDto.Message = "Faild";
            return BadRequest(_responseDto);
        }

        //[Authorize(Policy = "LeaderPolicy")]
        //[HttpPut("update-table/{lineCode}/{productCode}")]
        //public async Task<IActionResult> UpdateTable2(int lineCode, string productCode, [FromQuery] DateTime dateTime)
        //{
        //    var assignments = await _assignmentService.GetAssignments(lineCode, productCode, dateTime);
        //    var additionalOutput = await _additionalOutputService.GetAdditionalOutput(productCode, lineCode, dateTime);

        //    var dhId = await _dmSanPhamService.GetDhIdByProductCode(productCode);
        //    var chuyen = await _chuyenService.GetChuyenByCode(lineCode);
        //    var tongMayRa = await _eGmfContext.SoLuongMayRa(dhId, chuyen.IdChuyenOmm ?? 0, dateTime.Date);
        //    var boSung = await _additionalOutputService.GetAdditionalOutput(productCode, lineCode, dateTime);
        //    foreach (var assignment in assignments)
        //    {
        //        var tachGhep = await _assignmentService.GetAssignmentNotDefault(lineCode, assignment.TenTram, productCode, assignment.MaCongDoan, dateTime.Date);
        //        var slcn = tongMayRa + boSung.Quantity - tachGhep;

        //        if (assignment.IsDefault)
        //        {
        //            assignment.SanLuongCaNhan = slcn < 0 ? 0 : slcn;
        //        }
        //        else
        //        {
        //            var asm = await _assignmentService.GetAssignmentIsDefault(lineCode, assignment.TenTram, productCode, assignment.MaCongDoan, dateTime.Date);

        //            assignment.SanLuongCaNhan = assignment.TachGhep;
        //            asm.SanLuongCaNhan = slcn < 0 ? 0 : slcn;
        //            _assignmentService.Update(asm);
        //        }

        //        assignment.TongMayRa = tongMayRa;
        //        _assignmentService.Update(assignment);
        //    }
        //    additionalOutput.TotalOutput = tongMayRa;
        //    _additionalOutputService.Update(additionalOutput);
        //    if (await _userService.SaveAllChange())
        //    {
        //        _responseDto.Message = "Update successful";
        //        return Ok(_responseDto);
        //    }

        //    _responseDto.IsSuccess = false;
        //    _responseDto.Message = "Error while updating";
        //    return BadRequest(_responseDto);
        //}

        [HttpPut("{lineCode}/{productCode}")]
        public async Task<IActionResult> UpdateTable(int lineCode, string productCode, [FromQuery] DateTime dateTime)
        {
            var assignments = await _assignmentService.GetAssignments(lineCode, productCode, dateTime);
            var additionalOutput = await _additionalOutputService.GetAdditionalOutput(productCode, lineCode, dateTime);

            var dhId = await _dmSanPhamService.GetDhIdByProductCode(productCode);
            var chuyen = await _chuyenService.GetChuyenByCode(lineCode);
            var tongMayRa = await _eGmfContext.SoLuongMayRa(dhId, chuyen.IdChuyenOmm ?? 0, dateTime.Date);
            var boSung = await _additionalOutputService.GetAdditionalOutput(productCode, lineCode, dateTime);

            var stageCodes = assignments.Select(x => x.MaCongDoan).Distinct().ToList();
            foreach (var stageCode in stageCodes)
            {
                var assignmentsByDefault = assignments.Where(x => x.MaCongDoan == stageCode && x.IsDefault);
                var assignmentsByNotDefault = assignments.Where(x => x.MaCongDoan == stageCode && !x.IsDefault);
                int sumSplitColumn = assignmentsByNotDefault.Sum(x => x.TachGhep);
                var personalOutput = tongMayRa + boSung.Quantity - sumSplitColumn;
                foreach (var assignment in assignmentsByDefault)
                {
                    assignment.SanLuongCaNhan = personalOutput < 0 ? 0 : personalOutput;
                    _assignmentService.Update(assignment);
                }

                foreach (var assignment in assignmentsByNotDefault)
                {
                    assignment.SanLuongCaNhan = assignment.TachGhep;
                    _assignmentService.Update(assignment);
                }
            }
            var assignmentsByOrtherLine = assignments.Where(x => x.MaChuyen != x.ThuocChuyen);
            var employeeScans = await _employeeScanService.GetEmployeeScansByDateAsync(DateTime.Now);
            foreach (var assignment in assignmentsByOrtherLine)
            {
                var esByUserCode = employeeScans.Where(x => x.UserCode == assignment.SoThe && x.LineCode == assignment.MaChuyen).ToList();
                if (esByUserCode.Count > 0)
                {
                    assignment.StartTime = esByUserCode.Min(x => (x.CheckIn ?? DateTime.Now));
                    assignment.EndTime = esByUserCode.Max(x => (x.CheckOut ?? DateTime.MinValue));
                }
                _assignmentService.Update(assignment);
            }
            additionalOutput.TotalOutput = tongMayRa;
            _additionalOutputService.Update(additionalOutput);
            if (await _userService.SaveAllChange())
            {
                _responseDto.Message = "Update successful";
                return Ok(_responseDto);
            }

            _responseDto.IsSuccess = false;
            _responseDto.Message = "Error while updating";
            return BadRequest(_responseDto);
        }

        [HttpPut("update-table")]
        public async Task<IActionResult> UpdateTable2([FromQuery] ProductivityParams productivityParams)
        {
            var assignments = await _assignmentService.GetAssignments(productivityParams.LineCode, productivityParams.ProductCode, productivityParams.DateTime);
            var additionalOutput = await _additionalOutputService.GetAdditionalOutput(productivityParams.ProductCode, productivityParams.LineCode, productivityParams.DateTime);

            var dhId = await _dmSanPhamService.GetDhIdByProductCode(productivityParams.ProductCode);
            var chuyen = await _chuyenService.GetChuyenByCode(productivityParams.LineCode);
            var tongMayRa = await _eGmfContext.SoLuongMayRa(dhId, chuyen.IdChuyenOmm ?? 0, productivityParams.DateTime);
            var boSung = await _additionalOutputService.GetAdditionalOutput(productivityParams.ProductCode, productivityParams.LineCode, productivityParams.DateTime);

            var stageCodes = assignments.Select(x => x.MaCongDoan).Distinct().ToList();
            foreach (var stageCode in stageCodes)
            {
                var assignmentsByDefault = assignments.Where(x => x.MaCongDoan == stageCode && x.IsDefault);
                var assignmentsByNotDefault = assignments.Where(x => x.MaCongDoan == stageCode && !x.IsDefault);
                int sumSplitColumn = assignmentsByNotDefault.Sum(x => x.TachGhep);
                var personalOutput = tongMayRa + boSung.Quantity - sumSplitColumn;
                foreach (var assignment in assignmentsByDefault)
                {
                    assignment.SanLuongCaNhan = personalOutput < 0 ? 0 : personalOutput;
                    _assignmentService.Update(assignment);
                }

                foreach (var assignment in assignmentsByNotDefault)
                {
                    assignment.SanLuongCaNhan = assignment.TachGhep;
                    _assignmentService.Update(assignment);
                }
            }
            var assignmentsByOrtherLine = assignments.Where(x => x.MaChuyen != x.ThuocChuyen);
            var employeeScans = await _employeeScanService.GetEmployeeScansByDateAsync(DateTime.Now);
            foreach (var assignment in assignmentsByOrtherLine)
            {
                var esByUserCode = employeeScans.Where(x => x.UserCode == assignment.SoThe && x.LineCode == assignment.MaChuyen).ToList();
                if (esByUserCode.Count > 0)
                {
                    assignment.StartTime = esByUserCode.Min(x => (x.CheckIn ?? DateTime.Now));
                    assignment.EndTime = esByUserCode.Max(x => (x.CheckOut ?? DateTime.MinValue));
                }
                _assignmentService.Update(assignment);
            }
            additionalOutput.TotalOutput = tongMayRa;
            _additionalOutputService.Update(additionalOutput);
            if (await _userService.SaveAllChange())
            {
                _responseDto.Message = "Update successful";
                return Ok(_responseDto);
            }

            _responseDto.IsSuccess = false;
            _responseDto.Message = "Error while updating";
            return BadRequest(_responseDto);
        }


        [Authorize(Roles = "SCAN_MANAGEMENT")]
        [HttpPut("update-start-time/{assignmentId}/{startTime}")]
        public async Task<IActionResult> UpdateStartTime(long assignmentId, DateTime startTime)
        {
            var assignment = await _assignmentService.GetAssignment(assignmentId);
            if (assignment == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Not found";
                return BadRequest(_responseDto);
            }
            assignment.StartTime = startTime;
            _assignmentService.Update(assignment);
            if(await _userService.SaveAllChange())
            {
                _responseDto.Message = "Update successful";
                return Ok(_responseDto);
            }
            _responseDto.IsSuccess = false;
            _responseDto.Message = "Error while updating";
            return BadRequest(_responseDto);
        }

        [Authorize(Roles = "SCAN_MANAGEMENT")]
        [HttpPut("update-end-time/{assignmentId}/{endTime}")]
        public async Task<IActionResult> UpdateEndTime(long assignmentId, DateTime endTime)
        {
            var assignment = await _assignmentService.GetAssignment(assignmentId);
            if (assignment == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Not found";
                return BadRequest(_responseDto);
            }
            assignment.EndTime = endTime;
            _assignmentService.Update(assignment);
            if (await _userService.SaveAllChange())
            {
                _responseDto.Message = "Update successful";
                return Ok(_responseDto);
            }
            _responseDto.IsSuccess = false;
            _responseDto.Message = "Error while updating";
            return BadRequest(_responseDto);
        }

        [HttpPut("update-all/{date}")]
        public async Task<IActionResult> UpdateAll(DateTime date)
        {
            var assignments = await _assignmentService.GetAssignmentsByDate(date);
            //assignments = assignments.Where(x => x.MaChuyen == 6).ToList();

            foreach (var assignment in assignments)
            {
                assignment.ThuocChuyen = await GetLineCode(assignment.SoThe, date);
                _assignmentService.Update(assignment);
            }
            if (await _userService.SaveAllChange())
            {
                _responseDto.Message = "Update successful";
                return Ok(_responseDto);
            }
            _responseDto.Message = "Lỗi trong quá trình update";
            return Ok(_responseDto);
        }

        [HttpPut("update-from-line-code/{lineCode}/{productCode}/{date}")]
        public async Task<IActionResult> UpdateFromLineCode(int lineCode, string productCode, DateTime date)
        {
            var assignments = await _assignmentService.GetAssignments(lineCode, productCode, date);
            foreach (var assignment in assignments)
            {
                assignment.ThuocChuyen = await GetLineCode(assignment.SoThe, date);
                _assignmentService.Update(assignment);
            }
            if (await _userService.SaveAllChange())
            {
                _responseDto.Message = "Update successful";
                return Ok(_responseDto);
            }
            _responseDto.Message = "Lỗi trong quá trình update";
            return Ok(_responseDto);
        }

        [Authorize(Policy = "LeaderPolicy")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(long id)
        {
            var assignment = await _assignmentService.GetAssignment(id);
            if (assignment == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Assignment not found";
                return NotFound(_responseDto);
            }

            if (await _additionalOutputService.CheckIsComfirm(assignment.MaSanPham, assignment.MaChuyen ?? 0, assignment.Date.Date))
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Bảng đã khóa";
                return BadRequest(_responseDto);
            }

            _assignmentService.Delete(assignment.Id);
            _logService.Add(new Log
            {
                UserId = User.GetUserId(),
                ActivityLog = $"{User.GetUsername()} đã thực hiện hành động xóa công đoạn {assignment.TenCongDoan}, trạm {assignment.TenTram}, số thẻ {assignment.SoThe}, ngày {assignment.Date}, chuyền {assignment.MaChuyen}",
                CreatedAt = DateTime.Now
            });
            if (await _userService.SaveAllChange())
            {
                _responseDto.Message = "Delete successful";
                return Ok(_responseDto);
            }

            _responseDto.IsSuccess = false;
            _responseDto.Message = "Error while updating";
            return BadRequest(_responseDto);
        }

        [Authorize(Policy = "LeaderPolicy")]
        [HttpDelete("{lineCode}/{productCode}/{dateTime}")]
        public async Task<IActionResult> DeleteTable(int lineCode, string productCode, DateTime dateTime)
        {
            var assignments = await _assignmentService.GetAssignments(lineCode, productCode, dateTime);
            var additionOutput = await _additionalOutputService.GetAdditionalOutput(productCode, lineCode, dateTime);
            if (assignments == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "không tìm thấy phân công nào";
                return NotFound(_responseDto);
            }
            if(additionOutput!= null && additionOutput.IsConfirm)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Bảng đã khóa";
                return BadRequest(_responseDto);
            } else if(additionOutput!= null && !additionOutput.IsConfirm)
            {
                _additionalOutputService.Delete(additionOutput);
            }

            foreach (var assignment in assignments)
            {
                _assignmentService.Delete(assignment.Id);
            }
            _logService.Add(new Log
            {
                UserId = User.GetUserId(),
                ActivityLog = $"{User.GetUsername()} đã thực hiện hành động xóa bảng: {lineCode}, {productCode}, {dateTime}",
                CreatedAt = DateTime.Now
            });
            if (await _userService.SaveAllChange())
            {
                _responseDto.Message = "xóa thành công";
                return Ok(_responseDto);
            }
            _responseDto.IsSuccess = false;
            _responseDto.Message = "lỗi trong quá trình xóa";
            return BadRequest(_responseDto);
        }

        [Authorize(Policy = "LeaderPolicy")]
        [HttpDelete("delete-table")]
        public async Task<IActionResult> DeleteTable2([FromQuery] ProductivityParams productivityParams)
        {
            var assignments = await _assignmentService.GetAssignments(productivityParams.LineCode, productivityParams.ProductCode, productivityParams.DateTime);
            var additionOutput = await _additionalOutputService.GetAdditionalOutput(productivityParams.ProductCode, productivityParams.LineCode, productivityParams.DateTime);
            if (assignments == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "không tìm thấy phân công nào";
                return NotFound(_responseDto);
            }
            if (additionOutput != null && additionOutput.IsConfirm)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Bảng đã khóa";
                return BadRequest(_responseDto);
            }
            else if (additionOutput != null && !additionOutput.IsConfirm)
            {
                _additionalOutputService.Delete(additionOutput);
            }

            foreach (var assignment in assignments)
            {
                _assignmentService.Delete(assignment.Id);
            }
            _logService.Add(new Log
            {
                UserId = User.GetUserId(),
                ActivityLog = $"{User.GetUsername()} đã thực hiện hành động xóa bảng: {productivityParams.LineCode}, {productivityParams.ProductCode}, {productivityParams.DateTime}",
                CreatedAt = DateTime.Now
            });
            if (await _userService.SaveAllChange())
            {
                _responseDto.Message = "xóa thành công";
                return Ok(_responseDto);
            }
            _responseDto.IsSuccess = false;
            _responseDto.Message = "lỗi trong quá trình xóa";
            return BadRequest(_responseDto);
        }


        //[HttpPost("upload")]
        //public async Task<IActionResult> Upload(IFormFile file)
        //{
        //    if (file == null || file.Length == 0)
        //        return BadRequest("File not selected");

        //    List<object> dataList = new List<object>();
        //    ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

        //    using (var stream = new MemoryStream())
        //    {
        //        await file.CopyToAsync(stream);
        //        using (var package = new ExcelPackage(stream))
        //        {
        //            ExcelWorksheet worksheet = package.Workbook.Worksheets[0];
        //            int rowCount = worksheet.Dimension.Rows;
        //            int colCount = worksheet.Dimension.Columns;

        //            for (int row = 8; row <= rowCount; row++)
        //            {
        //                var user = await _userService.GetUserByCode(worksheet.Cells[row, 3].Text);
        //                if (user == null)
        //                {
        //                    continue;
        //                }
        //                user.QRCode = worksheet.Cells[row, 6].Text;
        //                _userService.Update(user);
        //                var data = new
        //                {
        //                    Stt = int.Parse(worksheet.Cells[row, 1].Text),
        //                    Chuyen = worksheet.Cells[row, 2].Text,
        //                    SoThe = worksheet.Cells[row, 3].Text,
        //                    Ho = worksheet.Cells[row, 4].Text,
        //                    Ten = worksheet.Cells[row, 5].Text,
        //                    IdThe = worksheet.Cells[row, 6].Text,
        //                    GhiChu = worksheet.Cells[row, 7].Text
        //                };
        //                dataList.Add(data);

        //            }
        //        }
        //    }

        //    if (await _assignmentService.SaveAllChange())
        //    {
        //        _responseDto.Message = "Thanh cong";
        //        return Ok(_responseDto);
        //    }

        //    return Ok(dataList);
        //}

        [HttpPost("update-line-code-by-table/{lineCode}/{productCode}/{dateTime}")]
        public async Task<IActionResult> UpdateLineCodeByTable(int lineCode, string productCode, DateTime dateTime)
        {
            var assignments = await _assignmentService.GetAssignments(lineCode, productCode, dateTime);
            if (assignments == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "không tìm thấy phân công nào";
                return NotFound(_responseDto);
            }
            foreach (var assignment in assignments)
            {
                assignment.ThuocChuyen = await GetLineCode(assignment.SoThe, dateTime);
                _assignmentService.Update(assignment);
            }
            if (await _userService.SaveAllChange())
            {
                _responseDto.Message = "Update successful";
                return Ok(_responseDto);
            }
            _responseDto.IsSuccess = false;
            _responseDto.Message = "Error while updating";
            return BadRequest(_responseDto);
        }

        [HttpPost("upload")]
        public async Task<IActionResult> Upload(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest("File not selected");

            List<object> dataList = new List<object>();
            List<string> userCodes = new();
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
            int dem = 0;
            using (var stream = new MemoryStream())
            {
                await file.CopyToAsync(stream);
                using (var package = new ExcelPackage(stream))
                {
                    ExcelWorksheet worksheet = package.Workbook.Worksheets[0];
                    int rowCount = worksheet.Dimension.Rows;
                    int colCount = worksheet.Dimension.Columns;
                    for (int row = 2; row <= 52; row++)
                    {
                        string stt = worksheet.Cells[row, 1].Text;
                        string line = worksheet.Cells[row, 2].Text;
                        string code = worksheet.Cells[row, 3].Text;
                        string name = worksheet.Cells[row, 4].Text;
                        var data = new
                        {
                            stt,
                            line,
                            code,
                            name
                        };
                        userCodes.Add(code);
                        dataList.Add(data);
                    }
                }
            }
            await _hrNhanVienService.SetLeader(userCodes);
            //if (await _hrNhanVienService.SaveAllChange())
            //{
            //    _responseDto.Result = dataList;
            //    _responseDto.Message = "Thanh cong" + dem;
            //    return Ok(_responseDto);
            //}

            return Ok(dataList);
        }

        [HttpPost("upload-card")]
        public async Task<IActionResult> UploadCard(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest("File not selected");

            List<object> dataList = new List<object>();
            List<string> userCodes = new();
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
            using (var stream = new MemoryStream())
            {
                await file.CopyToAsync(stream);
                using (var package = new ExcelPackage(stream))
                {
                    ExcelWorksheet worksheet = package.Workbook.Worksheets[0];
                    int rowCount = worksheet.Dimension.Rows;
                    int colCount = worksheet.Dimension.Columns;
                    for (int row = 2; row <= rowCount; row++)
                    {
                        string code = worksheet.Cells[row, 3].Text;
                        string name = worksheet.Cells[row, 4].Text;
                        string cardCode = worksheet.Cells[row, 5].Text;
                        long cc = long.Parse(cardCode == "" ? "0" : cardCode);
                        var data = new
                        {
                            code,
                            name,
                            cc
                        };
                        var user = await _userService.GetUserByCode(code);
                        if (user == null)
                        {
                            continue;
                        }
                        user.QRCode = cc.ToString();
                        _userService.Update(user);
                        dataList.Add(data);
                    }
                }
            }
            if (await _userService.SaveAllChange())
            {
                _responseDto.Result = dataList;
                _responseDto.Message = "Thanh cong";
                return Ok(_responseDto);
            }

            return Ok(dataList);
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
