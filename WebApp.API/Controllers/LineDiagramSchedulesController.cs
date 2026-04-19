using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebApp.API.Dtos;
using WebApp.API.Entities;
using WebApp.API.Extensions;
using WebApp.API.Helpers;
using WebApp.API.Services.IServices;

namespace WebApp.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LineDiagramSchedulesController : ControllerBase
    {
        private readonly ILineDiagramScheduleService _lineDiagramScheduleService;
        private readonly IAdditionalOutputService _additionalOutputService;
        private readonly IAssignmentService _assignmentService;
        private readonly IUserService _userService;
        private readonly IMapper _mapper;
        protected ResponseDto _responseDto;

        public LineDiagramSchedulesController(ILineDiagramScheduleService lineDiagramScheduleService, IMapper mapper, IUserService userService, IAssignmentService assignmentService, IAdditionalOutputService additionalOutputService)
        {
            _lineDiagramScheduleService = lineDiagramScheduleService;
            _mapper = mapper;
            _responseDto = new ResponseDto();
            _userService = userService;
            _assignmentService = assignmentService;
            _additionalOutputService = additionalOutputService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] LineDiagramScheduleParams lineDiagramScheduleParams)
        {
            var ldSchedules = await _lineDiagramScheduleService.GetLineDiagramSchedules(lineDiagramScheduleParams);

            Response.AddPaginationHeader(new PaginationHeader(ldSchedules.CurrentPage, ldSchedules.PageSize, ldSchedules.TotalCount, ldSchedules.TotalPages));

            _responseDto.Result = ldSchedules;
            return Ok(_responseDto);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(long id)
        {
            var ldSchedule = await _lineDiagramScheduleService.GetLineDiagramSchedule(id);

            if(ldSchedule == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Not found";
                return NotFound(_responseDto);
            }

            _responseDto.Result = ldSchedule;
            return Ok(_responseDto);
        }

        [HttpPost]
        public async Task<IActionResult> Add([FromBody]LineDiagramScheduleDto lineDiagramScheduleDto)
        {
            if(await _lineDiagramScheduleService.CheckLineDiagramSchedule(lineDiagramScheduleDto.LineCode, lineDiagramScheduleDto.ProductCode, lineDiagramScheduleDto.Date))
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "The entity has existsed";
                return BadRequest(_responseDto);
            }

            lineDiagramScheduleDto.StartTime = lineDiagramScheduleDto.Date.AddHours(7).AddMinutes(30);
            lineDiagramScheduleDto.EndTime = lineDiagramScheduleDto.Date.AddHours(17).AddMinutes(30);
            _lineDiagramScheduleService.Add(_mapper.Map<LineDiagramSchedule>(lineDiagramScheduleDto));
            if(await _userService.SaveAllChange())
            {
                _responseDto.Message = "Add successful";
                return Ok(_responseDto);
            }

            _responseDto.IsSuccess = false;
            _responseDto.Message = "Error while adding";
            return BadRequest(_responseDto);
        }
        [HttpPost("auto-add/{lineCode}/{date}")]
        public async Task<IActionResult> AutoAdd(int lineCode, DateTime date)
        {
            var productCodes = await _assignmentService.GetProductCodeByDate(date, lineCode);
            foreach (var productCode in productCodes)
            {

                if (!await _lineDiagramScheduleService.CheckLineDiagramSchedule(lineCode, productCode, date))
                {
                    _lineDiagramScheduleService.Add(new LineDiagramSchedule
                    {
                        LineCode = lineCode,
                        ProductCode = productCode,
                        StartTime = date.Date.AddHours(7).AddMinutes(30),
                        EndTime = date.Date.AddHours(17).AddMinutes(30),
                        Date = date.Date
                    });
                }
            }
            if (await _userService.SaveAllChange())
            {
                _responseDto.Message = "Add successful";
                return Ok(_responseDto);
            }
            _responseDto.IsSuccess = false;
            _responseDto.Message = "Error while adding";
            return BadRequest(_responseDto);
        }

        [HttpPost("auto-post")]
        public async Task<IActionResult> AddLDS([FromBody] DateTime date)
        {
            var assignments = await _assignmentService.GetAssignmentsByDate(date);
            var productCodes = assignments.Select(x => new { x.MaChuyen, x.MaSanPham }).Distinct();
            var dem = 0;

            foreach (var productCode in productCodes)
            {
                if (!await _lineDiagramScheduleService.CheckLineDiagramSchedule(productCode.MaChuyen ?? 0, productCode.MaSanPham, date.Date))
                {
                    _lineDiagramScheduleService.Add(new LineDiagramSchedule
                    {
                        LineCode = productCode.MaChuyen ?? 0,
                        ProductCode = productCode.MaSanPham,
                        StartTime = date.AddHours(7).AddMinutes(30),
                        EndTime = date.AddHours(17).AddMinutes(30),
                        Date = date.Date
                    });
                    dem++;
                }
            }

            if (await _userService.SaveAllChange())
            {
                _responseDto.Message = $"Add {dem} successful";
                return Ok(_responseDto);
            }

            _responseDto.IsSuccess = false;
            _responseDto.Message = "Error while adding";
            return BadRequest(_responseDto);
        }

        [HttpPut]
        public async Task<IActionResult> Update([FromQuery]LineDiagramScheduleDto lineDiagramScheduleDto)
        {
            var ldSchedule = await _lineDiagramScheduleService.GetLineDiagramSchedule(lineDiagramScheduleDto.Id);

            if (ldSchedule == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Không tìm thấy mã hàng";
                return NotFound(_responseDto);
            }
            if(await _additionalOutputService.CheckIsComfirm(ldSchedule.ProductCode, ldSchedule.LineCode, ldSchedule.Date))
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Bảng đã khóa";
                return BadRequest(_responseDto);
            }
            
            var assignments = await _assignmentService.GetAssignments(ldSchedule.LineCode, ldSchedule.ProductCode, ldSchedule.Date);
            //_mapper.Map(lineDiagramScheduleDto, ldSchedule);
            ldSchedule.ProductCodeCluster = lineDiagramScheduleDto.ProductCodeCluster;
            ldSchedule.DinhMuc = lineDiagramScheduleDto.DinhMuc ?? 0;
            lineDiagramScheduleDto.StartTime = lineDiagramScheduleDto.StartTime;
            lineDiagramScheduleDto.EndTime = lineDiagramScheduleDto.EndTime;
            _lineDiagramScheduleService.Update(ldSchedule);
            assignments.ForEach(x => { x.StartTime = lineDiagramScheduleDto.StartTime; x.EndTime = lineDiagramScheduleDto.EndTime; });
            _assignmentService.UpdateRange(assignments);

            if (await _userService.SaveAllChange())
            {
                _responseDto.Message = "Cập nhật thành công";
                return Ok(_responseDto);
            }

            _responseDto.IsSuccess = false;
            _responseDto.Message = "Lỗi trong quá trình cập nhật";
            return BadRequest(_responseDto);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(long id)
        {
            var ldSchedule = await _lineDiagramScheduleService.GetLineDiagramSchedule(id);
            if (ldSchedule == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Not found";
                return NotFound(_responseDto);
            }
            _lineDiagramScheduleService.Delete(ldSchedule);

            if (await _userService.SaveAllChange())
            {
                _responseDto.Message = "Delete successful";
                return Ok(_responseDto);
            }

            _responseDto.IsSuccess = false;
            _responseDto.Message = "Error while deleting";
            return BadRequest(_responseDto);
        }
    }
}
