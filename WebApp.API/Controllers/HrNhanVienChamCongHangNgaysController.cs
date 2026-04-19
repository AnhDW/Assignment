using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebApp.API.Dtos;
using WebApp.API.Extensions;
using WebApp.API.Helpers;
using WebApp.API.Service_HiTimeSheet.IService_HiTimeSheet;

namespace WebApp.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HrNhanVienChamCongHangNgaysController : ControllerBase
    {
        private readonly IHrNhanVienChamCongHangNgayService _hrNhanVienChamCongHangNgayService;
        private readonly IMapper _mapper;
        protected ResponseDto _responseDto;

        public HrNhanVienChamCongHangNgaysController(IHrNhanVienChamCongHangNgayService hrNhanVienChamCongHangNgayService, IMapper mapper)
        {
            _hrNhanVienChamCongHangNgayService = hrNhanVienChamCongHangNgayService;
            _mapper = mapper;
            _responseDto = new ResponseDto();
        }

        [HttpGet]
        public async Task<IActionResult> Get([FromQuery]HrNhanVienChamCongHangNgayParams leaveParams)
        {
            var result= await _hrNhanVienChamCongHangNgayService.GetAllAsync(leaveParams);
            Response.AddPaginationHeader(new PaginationHeader(result.CurrentPage, result.PageSize, result.TotalCount, result.TotalPages));
            _responseDto.Result = result;
            return Ok(_responseDto);
        }
        [HttpGet("{userCode}/{date}")]
        public async Task<IActionResult> Get(string userCode, DateOnly date)
        {
            _responseDto.Result = await _hrNhanVienChamCongHangNgayService.GetAsync(userCode, date);
            return Ok(_responseDto);
        }
    }
}
