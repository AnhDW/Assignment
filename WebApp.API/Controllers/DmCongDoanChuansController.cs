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
    public class DmCongDoanChuansController : ControllerBase
    {
        private readonly IDmCongDoanChuanService _dmCongDoanChuanService;
        private readonly INvSoDoChuyenTramCongDoanService _nvSoDoChuyenTramCongDoanService;
        private readonly IMapper _mapper;
        protected ResponseDto _responseDto;
        public DmCongDoanChuansController(IDmCongDoanChuanService dmCongDoanChuanService, IMapper mapper, INvSoDoChuyenTramCongDoanService nvSoDoChuyenTramCongDoanService)
        {
            _dmCongDoanChuanService = dmCongDoanChuanService;
            _mapper = mapper;
            _responseDto = new ResponseDto();
            _nvSoDoChuyenTramCongDoanService = nvSoDoChuyenTramCongDoanService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] DmCongDoanChuanParams dmCongDoanChuanParams)
        {
            var data = await _dmCongDoanChuanService.GetCongDoanChuan(dmCongDoanChuanParams);

            Response.AddPaginationHeader(new PaginationHeader(
                data.CurrentPage, data.PageSize, data.TotalCount, data.TotalPages));

            _responseDto.Result = data;
            return Ok(_responseDto);
        }

        [HttpGet("{soDoChuyen}/{tenTram}")]
        public async Task<IActionResult> GetProcesses(string soDoChuyen, string tenTram, [FromQuery] ProcessFilterDto processFilterDto)
        {
            var processCodes = await _nvSoDoChuyenTramCongDoanService.GetProcessCode(soDoChuyen, tenTram);
            var processes = await _dmCongDoanChuanService.GetMaCDByCodes(processCodes);
            if(processFilterDto.ProcessCode!=null)
            {
                processes = processes.Where(x => x.MaCongDoan!.Contains(processFilterDto.ProcessCode)).ToList();
            }

            if (processFilterDto.ProcessName != null)
            {
                processes = processes.Where(x => x.TenCongDoan!.Contains(processFilterDto.ProcessName)).ToList();

            }
            _responseDto.Result = processes;
            return Ok(_responseDto);
        }

        [HttpGet("{processCode}")]
        public async Task<IActionResult> GetById(string processCode)
        {
            var data = await _dmCongDoanChuanService.GetMaCDByCode(processCode);
            if(data == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Process code not found";
                return NotFound(_responseDto);
            }
            _responseDto.Result = data;
            return Ok(_responseDto);
        }
    }
}
