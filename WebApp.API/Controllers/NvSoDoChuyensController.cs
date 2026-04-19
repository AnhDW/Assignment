using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using WebApp.API.Dtos;
using WebApp.API.Extensions;
using WebApp.API.Helpers;
using WebApp.API.Service_HiPro.IService_HiPro;

namespace WebApp.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NvSoDoChuyensController : ControllerBase
    {
        private readonly INvSoDoChuyenService _nvSoDoChuyenService;
        private readonly IMapper _mapper;
        protected ResponseDto _responseDto;

        public NvSoDoChuyensController(INvSoDoChuyenService nvSoDoChuyenService, IMapper mapper)
        {
            _nvSoDoChuyenService = nvSoDoChuyenService;
            _mapper = mapper;
            _responseDto = new ResponseDto();
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery]NvSoDoChuyenParams nvSoDoChuyenParams)
        {
            var nvSoDoChuyens = await _nvSoDoChuyenService.GetAll(nvSoDoChuyenParams);

            Response.AddPaginationHeader(new PaginationHeader(
                nvSoDoChuyens.CurrentPage, nvSoDoChuyens.PageSize, nvSoDoChuyens.TotalCount, nvSoDoChuyens.TotalPages));

            _responseDto.Result = nvSoDoChuyens;
            return Ok(_responseDto);
        }

        [HttpGet("chuyen/{chuyenId}")]
        public async Task<IActionResult> GetAllByChuyen(string chuyenId)
        {
            var nvSoDoChuyens = await _nvSoDoChuyenService.GetByChuyen(chuyenId);

            _responseDto.Result = nvSoDoChuyens;
            return Ok(_responseDto);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(string id)
        {
            var nvSoDoChuyen = await _nvSoDoChuyenService.Get(id);

            if (nvSoDoChuyen == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "SDC not found";
                return NotFound(_responseDto);
            }

            _responseDto.Result = nvSoDoChuyen;
            return Ok(_responseDto);
        }

    }
}
