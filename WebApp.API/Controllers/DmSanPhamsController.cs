using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebApp.API.Dtos;
using WebApp.API.Extensions;
using WebApp.API.Helpers;
using WebApp.API.Service_HiPro.IService_HiPro;

namespace WebApp.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DmSanPhamsController : ControllerBase
    {
        private readonly IDmSanPhamService _dmSanPhamService;
        private readonly IMapper _mapper;
        protected ResponseDto _responseDto;
        public DmSanPhamsController(IDmSanPhamService dmSanPhamService, IMapper mapper)
        {
            _dmSanPhamService = dmSanPhamService;
            _mapper = mapper;
            _responseDto = new ResponseDto();
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] DmSanPhamParams dmSanPhamParams)
        {
            var sanPhams = await _dmSanPhamService.GetAll(dmSanPhamParams);

            Response.AddPaginationHeader(new PaginationHeader(
                sanPhams.CurrentPage, sanPhams.PageSize, sanPhams.TotalCount, sanPhams.TotalPages));

            _responseDto.Result = sanPhams;
            return Ok(_responseDto);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(string id)
        {
            var sanPham = await _dmSanPhamService.Get(id);
            if(sanPham == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "product not found";
                return NotFound(_responseDto);
            }

            _responseDto.Result = sanPham; 
            return Ok(_responseDto);
        }
    }
}
