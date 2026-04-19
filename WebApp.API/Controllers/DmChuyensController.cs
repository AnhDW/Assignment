using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebApp.API.Dtos;
using WebApp.API.Dtos_HiPro;
using WebApp.API.Extensions;
using WebApp.API.Helpers;
using WebApp.API.Service_HiPro.IService_HiPro;

namespace WebApp.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DmChuyensController : ControllerBase
    {
        private readonly IDmChuyenService _dmChuyenService;
        private readonly IMapper _mapper;
        protected ResponseDto _responseDto;

        public DmChuyensController(IDmChuyenService dmChuyenService, IMapper mapper)
        {
            _dmChuyenService = dmChuyenService;
            _mapper = mapper;
            _responseDto = new ResponseDto();
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] DmChuyenParams dmChuyenParams)
        {
            var chuyens = await _dmChuyenService.GetChuyens(dmChuyenParams);
            Response.AddPaginationHeader(new PaginationHeader(
                chuyens.CurrentPage, chuyens.PageSize, chuyens.TotalCount, chuyens.TotalPages));
            _responseDto.Result = chuyens;
            return Ok(_responseDto);
        }

        [HttpGet("lines")]
        public async Task<IActionResult> GetLines()
        {
            var lines = await _dmChuyenService.GetChuyens();
            if(lines == null)
            {
                return NoContent();
            }
            lines.Add(new DmChuyenDto
            {
                Oid = new Guid(),
                MaChuyen = 0,
                TenChuyen = "SELECT ALL"
            });
            _responseDto.Result = lines.OrderBy(x=>x.MaChuyen);
            return Ok(_responseDto);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(string id)
        {
            var chuyen = await _dmChuyenService.GetChuyen(id);
            if (chuyen == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Line not found";
                return NotFound(_responseDto);
            }

            _responseDto.Result = _mapper.Map<DmChuyenDto>(chuyen);
            return Ok(_responseDto);
        }
    }
}
