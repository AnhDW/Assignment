using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Drawing;
using System.Drawing.Printing;
using WebApp.API.Dtos;
using WebApp.API.Entities_HiPro;
using WebApp.API.Extensions;
using WebApp.API.Helpers;
using WebApp.API.Service_HiPro;
using WebApp.API.Service_HiPro.IService_HiPro;
using WebApp.API.Service_HiTimeSheet;
using WebApp.API.Service_HiTimeSheet.IService_HiTimeSheet;
using WebApp.API.Services.IServices;

namespace WebApp.API.Controllers
{
    //[Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly INvSoDoChuyenTramLaoDongService _sdcTLdService;
        private readonly IDmLaoDongService _dmLaoDongService;
        private readonly IDmChuyenService _chuyenService;
        private readonly IFeedbackService _feedbackService;
        private readonly IUserService _userService;
        private readonly IHrPhongBanService _hrPhongBanService;
        private readonly IHrNhanVienService _hrNhanVienService;
        private readonly IAssignmentService _assignmentService;
        private readonly IHrNhanVienChamCongHangNgayService _hrNhanVienChamCongHangNgayService;
        private readonly IHrNhanVienLichSuChuyenPhongService _hrNhanVienLichSuChuyenPhongService;
        private readonly IMapper _mapper;
        protected ResponseDto _response;
        public UsersController(IUserService userService, IMapper mapper, INvSoDoChuyenTramLaoDongService sdcTLdService, IFeedbackService feedbackService, IDmLaoDongService dmLaoDongService, IDmChuyenService chuyenService, IHrPhongBanService hrPhongBanService, IHrNhanVienService hrNhanVienService, IAssignmentService assignmentService, IHrNhanVienChamCongHangNgayService hrNhanVienChamCongHangNgayService, IHrNhanVienLichSuChuyenPhongService hrNhanVienLichSuChuyenPhongService)
        {
            _userService = userService;
            _response = new ResponseDto();
            _mapper = mapper;
            _sdcTLdService = sdcTLdService;
            _feedbackService = feedbackService;
            _dmLaoDongService = dmLaoDongService;
            _chuyenService = chuyenService;
            _hrPhongBanService = hrPhongBanService;
            _hrNhanVienService = hrNhanVienService;
            _assignmentService = assignmentService;
            _hrNhanVienChamCongHangNgayService = hrNhanVienChamCongHangNgayService;
            _hrNhanVienLichSuChuyenPhongService = hrNhanVienLichSuChuyenPhongService;
        }

        [HttpGet]
        public async Task<IActionResult> GetUsers([FromQuery]UserParams userParams)
        {
            List<string> userCodes = new();
            if (userParams.Date != null) 
            { 
                userCodes = await _hrNhanVienLichSuChuyenPhongService.GetUserCodeMonth(userParams.Date.Value.Month);
            }
            var users = await _userService.GetUsers(userParams, userCodes);
            Response.AddPaginationHeader(new PaginationHeader(users.CurrentPage, users.PageSize, users.TotalCount, users.TotalPages));
            var tasks = new List<Task>();
            foreach (var user in users)
            {
                tasks.Add(Task.Run(async () =>
                {
                    var lineCode = await GetLineCode(user.Code!, userParams.Date ?? DateTime.Now);
                    var chuyen = await _chuyenService.GetChuyenByCodeAsync(lineCode);
                    var leave = await _hrNhanVienChamCongHangNgayService.GetAsync(user.Code, DateOnly.FromDateTime(userParams.Date ?? DateTime.Now));

                    user.LineName = chuyen != null ? chuyen.TenChuyen : null;
                    user.LeaveCode = leave != null ? leave.LeaveCode : null;
                }));
            }
            await Task.WhenAll(tasks);
            _response.Result = users;
            return Ok(_response);
        }

        [HttpGet("list-users")]
        public async Task<IActionResult> GetUsers()
        {
            var users = await _userService.GetUsers();
            _response.Result = users;
            return Ok(_response);
        }

        [HttpGet("{userId}")]
        public async Task<IActionResult> GetUserById(string userId)
        {
            var user = await _userService.GetUserById(userId);
            if (user == null)
            {
                _response.IsSuccess = false;
                _response.Message = "User not found";
                return BadRequest(_response);
            }
            _response.Result = _mapper.Map<UserDto>(user);
            return Ok(_response);
        }

        [HttpGet("qr-code/{qrCode}")]
        public async Task<IActionResult> GetUserByQrCode(string qrCode)
        {
            var user = await _userService.GetUserByQrCode(qrCode);
            if (user == null)
            {
                _response.IsSuccess = false;
                _response.Message = "User not found";
                return BadRequest(_response);
            }
            _response.Result = _mapper.Map<UserDto>(user);
            return Ok(_response);
        }

        [HttpPut("update-all")]
        public async Task<IActionResult> UpdateAll()
        {
            var users = await _userService.GetApplicationUsers();
            users = users.Where(x => x.Code==x.FullName).ToList();
            var hrNhanVien = await _hrNhanVienService.GetByUserCodes(users.Select(x=>x.Code).ToList()!);
            int dem = 0;
            foreach (var user in users)
            {
                user.FullName = hrNhanVien.FirstOrDefault(x => x.SoThe == user.Code)?.HoTen!;
                _userService.Update(user);
                //var lineCode = await GetLineCode(user.Code!);
                //var line = await _chuyenService.GetChuyenByCode(lineCode);
                //if (user.LineCode == lineCode)
                //    continue;

                //if (line != null)
                //{
                //    user.LineCode = lineCode;
                //    dem++;
                //}
                //else
                //{
                //    user.LineCode = null;
                //    _userService.Update(user);
                //    dem++;
                //}

            }
            if(await _userService.SaveAllChange())
            {
                _response.Message = $"Cập nhật {dem} user thành công";
                return Ok(_response);
            }
            _response.Result = users;
            _response.Message = "Không có user nào đc cập nhật";
            return BadRequest(_response);
        }

        [HttpPut("update-line")]
        public async Task<IActionResult> UpdateAll2()
        {
            var lines = await _chuyenService.GetChuyens();
            int success = 0;
            int fail = 0;

            List<Task> lineTasks = new List<Task>();
            foreach (var line in lines)
            {
                lineTasks.Add(Task.Run(async () =>
                {

                    var userCodes = await _hrNhanVienService.GetUserCodesByPhongBanIdAsync(await _hrPhongBanService.GetHrPhongBanIdByLineCodeAsync(line.MaChuyen ?? -100));
                    //var applicationUsers = await _userService.GetApplicationUsersByCodesAsync(userCodes);

                    List<Task> userTasks = new List<Task>();
                    foreach (var userCode in userCodes)
                    {
                        userTasks.Add(Task.Run(async () =>
                        {
                            if(await _userService.UpdateLineCodeAsync(userCode, line.MaChuyen ?? -100))
                            {
                                success++;
                            }
                            else
                            {
                                fail++;
                            }
                        }));
                    }
                    await Task.WhenAll(userTasks);
                }));
            }
            await Task.WhenAll(lineTasks);

            _response.Message = $"Tổng:{success + fail} \nCập nhật thành công: {success} \nCòn lại: {fail}";
            return Ok(_response);
        }

        [HttpGet("migration-users/{lineCode}")]
        public async Task<IActionResult> MigrationUser(int lineCode, [FromQuery] DateTime date)

        {
            var userCodes = await _assignmentService.GetMigrationUserCode(date.Date, lineCode);
            var users = await _userService.GetUsersByCodes(userCodes);
            if(users.Count() == 0)
            {
                _response.Message = $"Không có sự tách ghép nào từ chuyền {lineCode} trong ngày {date.Date}";
                return Ok(_response);
            }

            _response.Result = users;
            return Ok(_response);
        }
        
        //[HttpPost("synchronous")]
        //public async Task<IActionResult> Synchronus()
        //{
        //    var hrNhanViensTask = _hrNhanVienService.GetUsersAsync();
        //    var dmLaoDongsTask = _dmLaoDongService.GetUsersAsync();
        //    await Task.WhenAll(hrNhanViensTask, dmLaoDongsTask);

        //    var hrNhanViens = hrNhanViensTask.Result;
        //    var dmLaoDongs = dmLaoDongsTask.Result;
        //    var existsCodes = dmLaoDongs.Select(x=>x.SoThe).ToList();
        //    hrNhanViens = hrNhanViens.Where(x=> !existsCodes.Contains(x.SoThe)).ToList();
        //    foreach (var item in hrNhanViens)
        //    {
        //        _dmLaoDongService.AddUser(new DmLaoDong
        //        {
        //            Oid = Guid.NewGuid(),
        //            SoThe = item.SoThe,
        //            HoTen = item.HoTen,
        //            ChucVu = Guid.Parse("6B47F9B2-466E-49CF-AC3D-55C06E574AB4"),
        //            DaNghi = false,
        //            NghiThaiSan = false,
        //            DaChuyenBp = false,
        //        });
        //    }

        //    if (await _dmLaoDongService.SaveAllChange())
        //    {
        //        _response.Result = hrNhanViens;
        //        _response.Message = $"Registration Success {hrNhanViens.Count} user";
        //        return Ok(_response);
        //    }

        //    _response.Message = "There are no new users";
        //    return Ok(_response);
        //}

        [HttpPost("synchronous")]
        public async Task<IActionResult> SynchronusBG()
        {
            var phongBan = await _hrPhongBanService.GetHrPhongBans();
            var phongBanIds = phongBan.Where(x => int.Parse(x.MaChuyen ?? "0") > 0).Select(x => x.Id).ToList();
            var userCodesHts = await _hrNhanVienLichSuChuyenPhongService.GetUserCodeByDepartmentIdsAndDateAsync(phongBanIds, DateTime.Now.Date);
            var dmLd = await _dmLaoDongService.GetUsersAsync();
            var userCodesHl = dmLd.Select(x => x.SoThe).ToList();

            var addUserCodes = userCodesHts.Except(userCodesHl).ToList();
            var delUserCodes = userCodesHl.Except(userCodesHts).ToList();
            var hrNhanViensTask = _hrNhanVienService.GetByUserCodes(addUserCodes);
            var dmLaoDongsTask = _dmLaoDongService.GetUsersAsync(delUserCodes);
            var dmLaoDongConDiLamTask = _dmLaoDongService.GetUsersAsync(userCodesHts); //nhân viên còn làm việc

            await Task.WhenAll(hrNhanViensTask, dmLaoDongsTask, dmLaoDongConDiLamTask);

            var hrNhanViens = hrNhanViensTask.Result;
            var dmLaoDongs = dmLaoDongsTask.Result;
            var dmLaoDongConDiLam = dmLaoDongConDiLamTask.Result.Where(x => x.DaNghi == true).ToList();

            foreach (var item in hrNhanViens)
            {
                _dmLaoDongService.AddUser(new DmLaoDong
                {
                    Oid = Guid.NewGuid(),
                    SoThe = item.SoThe,
                    HoTen = item.HoTen,
                });
            }

            foreach (var item in dmLaoDongs)
            {
                item.DaNghi = true;
                _dmLaoDongService.UpdateUser(item);
            }

            foreach (var item in dmLaoDongConDiLam)
            {
                item.DaNghi = false;
                _dmLaoDongService.UpdateUser(item);
            }

            if (await _dmLaoDongService.SaveAllChange())
            {
                _response.Result = new { addUserCodes, delUserCodes };
                _response.Message = $"Số nhân viên mới: {addUserCodes.Count}\n Nhân viên nghỉ làm: {delUserCodes.Count}";
                return Ok(_response);
            }
            _response.Message = "There are no new users";
            return Ok(_response);
        }

        [HttpPut("synchronous-line")]
        public async Task<IActionResult> SynchronusLine()
        {
            var lines = await _chuyenService.GetChuyens();
            int success = 0, fail = 0;
            var tasks = new List<Task>();
            foreach(var line in lines)
            {
                tasks.Add(Task.Run(async () =>
                {
                    var phongBanIds = await _hrPhongBanService.GetHrPhongBanIdByLineCodeAsync(line.MaChuyen ?? -100);
                    var userCodes = await _hrNhanVienLichSuChuyenPhongService.GetUserCodeByDepartmentAndDateAsync(phongBanIds, DateTime.Now.Date);
                    var laoDongs = await _dmLaoDongService.GetUsersAsync(userCodes);
                    var laoDongTasks = new List<Task>();
                    foreach (var laoDong in laoDongs)
                    {
                        laoDongTasks.Add(Task.Run(async () =>
                        {
                            if (await _dmLaoDongService.UpdateLineAsync(laoDong.SoThe!, line.Oid))
                            {
                                success += 1;
                            }
                            else
                            {
                                fail += 1;
                            }
                        }));
                    }
                    await Task.WhenAll(laoDongTasks);
                }));
            }
            await Task.WhenAll(tasks);

            _response.Message = $"Cập nhật {success} người / còn lại {fail} người";
            return Ok(_response);
        }

        //[HttpPut("update-the-workers-who-have-thought-about-work")]
        //public async Task<IActionResult> UpdateTheWorkersWhoHaveThoughtAboutWork()
        //{
        //    var phongBan = await _hrPhongBanService.GetHrPhongBans();
        //    var phongBanIds = phongBan.Where(x => int.Parse(x.MaChuyen ?? "0") > 0).Select(x => x.Id).ToList();
        //    var userCodesHts = await _hrNhanVienLichSuChuyenPhongService.GetUserCodeByDepartmentIdsAndDateAsync(phongBanIds, DateTime.Now.Date);
            
        //    var dmLaoDongsTask = await _dmLaoDongService.GetUsersAsync(userCodesHts);

        //    foreach(var laoDong in dmLaoDongsTask)
        //    {
        //        laoDong.DaNghi = false;
        //        _dmLaoDongService.UpdateUser(laoDong);
        //    }

        //    if (await _dmLaoDongService.SaveAllChange())
        //    {
        //        _response.Message = "Cập nhật thành công";
        //        return Ok(_response);
        //    }
        //    _response.IsSuccess = false;
        //    _response.Message = "Lỗi trong quá trình cập nhật";
        //    return BadRequest(_response);
        //}

        [HttpPut("synchronous-name")]
        public async Task<IActionResult> SynchronusName()
        {
            var hrNhanViensTask = _hrNhanVienService.GetUsersAsync();
            var dmLaoDongsTask = _dmLaoDongService.GetUsersAsync();
            await Task.WhenAll(hrNhanViensTask, dmLaoDongsTask);

            var hrNhanViens = hrNhanViensTask.Result;
            var dmLaoDongs = dmLaoDongsTask.Result;
            var result = hrNhanViens.Where(nv1 => dmLaoDongs.Any(nv2 => nv1.SoThe == nv2.SoThe && nv1.HoTen != nv2.HoTen)).ToList();
            var list = new List<Object>();
            foreach (var item in result)
            {

                var hl = dmLaoDongs.FirstOrDefault(x => x.SoThe == item.SoThe);
                list.Add(new
                {
                    item,
                    hl
                });
                if (hl != null)
                {

                    hl.HoTen = item.HoTen;
                    _dmLaoDongService.UpdateUser(hl);
                }
            }

            if (await _dmLaoDongService.SaveAllChange())
            {
                _response.Result = hrNhanViens;
                _response.Message = $"Registration Success {hrNhanViens.Count} user";
                return Ok(_response);
            }
            _response.Result = list;
            _response.Message = "There are no new users";
            return Ok(_response);
        }

        [HttpPut("synchronous-name-htl-to-asm")]
        public async Task<IActionResult> SynchronusName2()
        {
            var hrNhanViensTask = _hrNhanVienService.GetUsersAsync();
            var usersTask = _userService.GetApplicationUsersAsync();
            await Task.WhenAll(hrNhanViensTask, usersTask);

            var hrNhanViens = hrNhanViensTask.Result;
            var users = usersTask.Result;
            var result = hrNhanViens.Where(nv1 => users.Any(nv2 => nv1.SoThe == nv2.Code && nv1.HoTen != nv2.FullName)).ToList();
            var list = new List<Object>();
            foreach (var item in result)
            {

                var asm = users.FirstOrDefault(x => x.Code == item.SoThe);
                list.Add(new
                {
                    item,
                    asm
                });
                if (asm != null)
                {

                    asm.FullName = item.HoTen;
                    _userService.Update(asm);
                }
            }

            if (await _userService.SaveAllChange())
            {
                _response.Result = hrNhanViens;
                _response.Message = $"Registration Success {hrNhanViens.Count} user";
                return Ok(_response);
            }
            _response.Result = list;
            _response.Message = "There are no new users";
            return Ok(_response);
        }

        [HttpPut("set-id-card/{userCode}/{idCard}")]
        public async Task<IActionResult> SetIdCard(string userCode, string idCard)
        {
            var user = await _userService.GetUserByCode(userCode);
            if (user == null)
            {
                _response.IsSuccess = false;
                _response.Message = "User not found";
                return NotFound(_response);
            }
            user.QRCode = idCard;
            _userService.Update(user);
            if (await _userService.SaveAllChange())
            {
                _response.Message = "Cập nhật thành công";
                return Ok(_response);
            }

            _response.IsSuccess = false;
            _response.Message = "Lỗi trong quá trình cập nhật";
            return BadRequest(_response);
        }

        [HttpPut("set-unlock/{unlock}")]
        public async Task<IActionResult> SetUnlock(bool unlock, [FromBody] List<string> userCode)
        {
            var users = await _userService.GetApplicationUsersByCodes(userCode);
            if (users.Count == 0)
            {
                return NoContent();
            }

            foreach (var user in users)
            {
                user.Unlock = unlock;
                _userService.Update(user);
            }

            if(await _userService.SaveAllChange())
            {
                _response.Message = "Cập nhật thành công";
                return Ok(_response);
            }

            _response.IsSuccess = false;
            _response.Message = "Lỗi trong quá trình cập nhật";
            return BadRequest(_response);
        }

        [HttpPut("set-lock-leave-code/{lockLeaveCode}")]
        public async Task<IActionResult> SetLockLeaveCode(bool lockLeaveCode, [FromBody] List<string> userCode)
        {
            var users = await _userService.GetApplicationUsersByCodes(userCode);
            if (users.Count == 0)
            {
                return NoContent();
            }

            foreach (var user in users)
            {
                user.LockLeaveCode = lockLeaveCode;
                _userService.Update(user);
            }

            if (await _userService.SaveAllChange())
            {
                _response.Message = "Cập nhật thành công";
                return Ok(_response);
            }

            _response.IsSuccess = false;
            _response.Message = "Lỗi trong quá trình cập nhật";
            return BadRequest(_response);
        }

        [HttpPut("update-is-leaved")]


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
