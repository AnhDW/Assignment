using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApp.API.Dtos;
using WebApp.API.Entities;
using WebApp.API.Extensions;
using WebApp.API.Service_HiPro.IService_HiPro;
using WebApp.API.Services;
using WebApp.API.Services.IServices;

namespace WebApp.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LocksController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly IUserLineService _userLineService;
        private readonly IAdditionalOutputService _additionalOutputService;
        private readonly IAssignmentService _assignmentService;
        private readonly IDmChuyenService _chuyenService;
        private readonly IMapper _mapper;
        private readonly ILockService _lockService;
        protected ResponseDto _responseDto;

        public LocksController(IUserLineService userLineService, IAdditionalOutputService additionalOutputService, IMapper mapper, ILockService lockService, IUserService userService, IDmChuyenService chuyenService, IAssignmentService assignmentService)
        {
            _userLineService = userLineService;
            _additionalOutputService = additionalOutputService;
            _mapper = mapper;
            _lockService = lockService;
            _responseDto = new ResponseDto();
            _userService = userService;
            _chuyenService = chuyenService;
            _assignmentService = assignmentService;
        }

        [Authorize(Roles ="LOCK_ALL")]
        [HttpGet("warning/{date}")]
        public async Task<IActionResult> Warning(DateTime date)
        {
            var user = await _userService.GetUserById(User.GetUserId());
            if (user == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Không đủ quyền";
                return BadRequest(_responseDto);
            }

            var userLines = await _userLineService.GetUserLines(user.Code!);
            var lineCodes = userLines.OrderBy(x=>x.LineCode).Select(x => x.LineCode).ToList();
            var warning = new List<string>();
            foreach (var lineCode in lineCodes)
            {
                var productCode = "";
                var line = await _chuyenService.GetChuyenByCode(lineCode ?? -100);
                var additionalOutputs = await _additionalOutputService.GetByLine(lineCode ?? -100, date);
                additionalOutputs = additionalOutputs.Where(x=>!x.IsConfirm).ToList();
                if (additionalOutputs.Count == 0) continue;
                foreach (var additionalOutput in additionalOutputs)
                {
                    productCode += additionalOutput.ProductCode + ", ";
                }
                warning.Add($"{line.TenChuyen}: các mã {productCode.Substring(0, productCode.Length - 2)} chưa khóa bảng");
            }

            if (warning.Count > 0)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Result = warning;
                _responseDto.Message = "Chưa thể khóa";
                return Ok(_responseDto);
            }

            _responseDto.Message = "Có thể khóa";
            return Ok(_responseDto);
        }

        [Authorize]
        [HttpGet("check-promulgate/{date}")]
        public async Task<IActionResult> ChekPromulgate(DateTime date)
        {
            var user = await _userService.GetUserById(User.GetUserId());
            if (user == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Không đủ quyền";
                return BadRequest(_responseDto);
            }

            var userLines = await _userLineService.GetUserLines(user.Code!);
            var lineCodes = userLines.OrderBy(x => x.LineCode).Select(x => x.LineCode).ToList();
            var warning = new List<string>();
            var assignments = await _assignmentService.GetAssignmentsByDate(date);
            foreach (var lineCode in lineCodes)
            {
                var line = await _chuyenService.GetChuyenByCode(lineCode ?? -100);
                var productCodes = assignments.Where(x => x.MaChuyen == lineCode).Select(x=>x.MaSanPham).Distinct().ToList();
                if (productCodes.Count > 0)
                    continue;
                
                warning.Add($"{line.TenChuyen}: chưa được ban hành");
            }

            _responseDto.Result = warning;
            return Ok(_responseDto);
        }

        [Authorize(Roles = "LOCK_ALL")]
        [HttpGet("check-lock/{date}")]
        public async Task<IActionResult> CheckLock(DateTime date)
        {
            var isLock = await _lockService.CheckLock(date, User.GetUserId());
            _responseDto.Result = isLock;
            _responseDto.Message = isLock == true ? "Đã khóa" : "Chưa khóa";
            return Ok(_responseDto);
        }

        [Authorize(Roles ="LOCK_ALL")]
        [HttpPut("lock-all/{date}/{isLocked}")]
        public async Task<IActionResult> LockAll(DateTime date, bool isLocked)
        {
            var lockEntity = await _lockService.GetLock(date, User.GetUserId());
            if(lockEntity == null)
            {
                _lockService.Add(new Lock
                {
                    UserId = User.GetUserId(),
                    IsLocked = isLocked,
                    DateLock = date
                });
            }
            else
            {
                lockEntity.IsLocked = isLocked;
                _lockService.Update(lockEntity);
            }
            if(await _userService.SaveAllChange())
            {
                _responseDto.Message = isLocked == false ? "Mở khóa thành công" : "Khóa thành công";
                return Ok(_responseDto);
            }

            _responseDto.IsSuccess = false;
            _responseDto.Message = "Lỗi trong quá trình khóa";
            return BadRequest(_responseDto);
        }

    }
}
