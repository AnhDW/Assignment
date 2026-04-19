using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using System;
using WebApp.API.Dtos;
using WebApp.API.Dtos_HiTimeSheet;
using WebApp.API.Entities_HiTimeSheet;
using WebApp.API.Service_HiTimeSheet;
using WebApp.API.Service_HiTimeSheet.IService_HiTimeSheet;
using WebApp.API.Services.IServices;

namespace WebApp.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HrLyDoVangsController : ControllerBase
    {
        private readonly HiTimeSheetContext _hiTimeSheetContext;
        private readonly IHrLyDoVangService _hrLyDoVangService;
        private readonly IHrPhongBanService _hrPhongBanService;
        private readonly IHrNhanVienService _hrNhanVienService;
        private readonly IAssignmentService _assignmentService;
        private readonly IUserService _userService;
        private readonly IAdditionalOutputService _additionalOutputService;
        private readonly IHrNhanVienChamCongHangNgayService _hrNhanVienChamCongHangNgayService;
        private readonly IMapper _mapper;
        protected ResponseDto _responseDto;

        public HrLyDoVangsController(HiTimeSheetContext hiTimeSheetContext, IHrLyDoVangService hrLyDoVangService, IHrPhongBanService hrPhongBanService, IMapper mapper, IAssignmentService assignmentService, IUserService userService, IHrNhanVienService hrNhanVienService, IAdditionalOutputService additionalOutputService, IHrNhanVienChamCongHangNgayService hrNhanVienChamCongHangNgayService)
        {
            _hiTimeSheetContext = hiTimeSheetContext;
            _hrLyDoVangService = hrLyDoVangService;
            _hrPhongBanService = hrPhongBanService;
            _mapper = mapper;
            _responseDto = new ResponseDto();
            _assignmentService = assignmentService;
            _userService = userService;
            _hrNhanVienService = hrNhanVienService;
            _additionalOutputService = additionalOutputService;
            _hrNhanVienChamCongHangNgayService = hrNhanVienChamCongHangNgayService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var dsLoaiVang = await _hrLyDoVangService.GetAll();
            _responseDto.Result = dsLoaiVang;
            return Ok(dsLoaiVang);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var loaivang = await _hrLyDoVangService.Get(id);
            _responseDto.Result = loaivang;
            return Ok(loaivang);
        }

        [HttpGet("{lineCode}/{date}")]
        public async Task<IActionResult> GetAllLDV(int lineCode, DateTime date)
        {
            var department = await _hrPhongBanService.GetHrPhongBanByLineCode(lineCode);
            var ldv = await _hrLyDoVangService.GetLDVT(department.MaPhongBan!, date);
            //var ldv = await _hrNhanVienChamCongHangNgayService.GetLdvAsync(DateOnly.FromDateTime(date), department.Id);

            if (department==null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Chuyền này không nằm trong phòng ban";
                return NotFound(_responseDto);
            }

            var assignments = await _assignmentService.GetAssignmentsThuocChuyen(lineCode, date);
            var leaveCodeAsm = assignments.Where(x => x.LeaveCode != null).ToList();
            leaveCodeAsm.ForEach(x => x.LeaveCode = null);
            _assignmentService.UpdateRange(leaveCodeAsm);
            foreach (var item in ldv)
            {
                var assignmentsLdv = assignments.Where(x => x.SoThe == item.SoThe && x.Date == date.Date).ToList();
                assignmentsLdv.ForEach(x => x.LeaveCode = item.LeaveCode);
                _assignmentService.UpdateRange(assignmentsLdv);
            }
            await _userService.SaveAllChange();

            _responseDto.Result = ldv;
            return Ok(_responseDto);
        }

        [HttpGet("test/{lineCode}/{date}")]
        public async Task<IActionResult> GetTestLDV(int lineCode, DateTime date)
        {
            var department = await _hrPhongBanService.GetHrPhongBanByLineCode(lineCode);
            //var ldv = await _hrLyDoVangService.GetLDVT(department.MaPhongBan!, date);
            var ldv = await _hrNhanVienChamCongHangNgayService.GetLdvAsync(DateOnly.FromDateTime(date), department.Id);

            if (department == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Chuyền này không nằm trong phòng ban";
                return NotFound(_responseDto);
            }

            var assignments = await _assignmentService.GetAssignmentsThuocChuyen(lineCode, date);
            var leaveCodeAsm = assignments.Where(x => x.LeaveCode != null).ToList();
            leaveCodeAsm.ForEach(x => x.LeaveCode = null);
            _assignmentService.UpdateRange(leaveCodeAsm);
            foreach (var item in ldv)
            {
                var assignmentsLdv = assignments.Where(x => x.SoThe == item.SoThe && x.Date == date.Date).ToList();
                assignmentsLdv.ForEach(x => x.LeaveCode = item.LeaveCode);
                _assignmentService.UpdateRange(assignmentsLdv);
            }
            await _userService.SaveAllChange();

            _responseDto.Result = ldv;
            return Ok(_responseDto);
        }

        [HttpPut("{lineCode}/{date}")]
        public async Task<IActionResult> UpdateAllLDV(int lineCode, DateTime date)
        {
            var department = await _hrPhongBanService.GetHrPhongBanByLineCode(lineCode);
            var ldv = await _hrLyDoVangService.GetLDVT(department.MaPhongBan!, date);

            if (department == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Chuyền này không nằm trong phòng ban";
                return NotFound(_responseDto);
            }
            var assignments = await _assignmentService.GetAssignmentsThuocChuyen(lineCode, date);
            var leaveCodeAsm = assignments.Where(x => x.LeaveCode != null).ToList();
            leaveCodeAsm.ForEach(x => x.LeaveCode = null);
            foreach (var item in ldv)
            {
                var assignmentsLdv = assignments.Where(x => x.SoThe == item.SoThe && x.Date == date.Date).ToList();
                assignmentsLdv.ForEach(x => x.LeaveCode = item.LeaveCode);
                _assignmentService.UpdateRange(assignmentsLdv);
            }
            if(await _userService.SaveAllChange())
            {
                _responseDto.Message = "Cập nhật thành công";
                return Ok(_responseDto);
            }

            return Ok(_responseDto);
        }

        [HttpPut]
        public async Task<IActionResult> Update([FromBody]UpdateLyDoVangTre updateLyDoVangTre)
        {
            var assignments = await _assignmentService.GetAssignments(updateLyDoVangTre.UserCode, updateLyDoVangTre.Date);
            var dsLoaiVang = await _hrLyDoVangService.GetAll();

            foreach (var assignment in assignments)
            {
                assignment.LeaveCode = updateLyDoVangTre.LeaveCode;
            }

            _assignmentService.UpdateRange(assignments);
            _hrLyDoVangService.Update(updateLyDoVangTre.UserCode, updateLyDoVangTre.Date, updateLyDoVangTre.LeaveCode!, updateLyDoVangTre.Note!);
            await _userService.SaveAllChange();
            return Ok(_responseDto);
        }

       
    }
}
