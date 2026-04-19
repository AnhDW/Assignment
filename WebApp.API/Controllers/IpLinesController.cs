using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebApp.API.Dtos;
using WebApp.API.Entities;
using WebApp.API.Service_HiPro.IService_HiPro;
using WebApp.API.Services.IServices;

namespace WebApp.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class IpLinesController : ControllerBase
    {
        private readonly IIpLineService _ipLineService;
        private readonly IDmChuyenService _chuyenService;
        private readonly IUserService _userService;
        private readonly IMapper _mapper;
        protected ResponseDto _responseDto;

        public IpLinesController(IIpLineService ipLineService, IMapper mapper, IUserService userService, IDmChuyenService chuyenService)
        {
            _ipLineService = ipLineService;
            _mapper = mapper;
            _responseDto = new ResponseDto();
            _userService = userService;
            _chuyenService = chuyenService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var ipLines = await _ipLineService.GetIpLines();

            _responseDto.Result = ipLines;
            return Ok(_responseDto);
        }

        [HttpGet("{lineCode}")]
        public async Task<IActionResult> Get(int lineCode)
        {
            var ipLine = await _ipLineService.GetIpLine(lineCode);
            if(ipLine == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Ip line not found";
                return NotFound(_responseDto);
            }

            _responseDto.Result = ipLine;
            return Ok(_responseDto);
        }

        [HttpPost]
        public async Task<IActionResult> Add([FromBody] IpLineDto ipLineDto)
        {
            var check = await _ipLineService.CheckIpLine(ipLineDto.Ip, ipLineDto.LineCode);
            if (check)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Ip already exists";
                return BadRequest(_responseDto);
            }

            _ipLineService.Add(_mapper.Map<IpLine>(ipLineDto));
            if(await _userService.SaveAllChange())
            {
                _responseDto.Message = "Add successful";
                return Ok(_responseDto);
            }

            _responseDto.IsSuccess = false;
            _responseDto.Message = "Error while adding";
            return BadRequest(_responseDto);
        }

        [HttpPost("add-all")]
        public async Task<IActionResult> AddAll()
        {
            var lines = await _chuyenService.GetChuyens();

            foreach (var line in lines) {
                var check = await _ipLineService.GetIpLine(line.MaChuyen ?? 0);
                if (check == null)
                {
                    _ipLineService.Add(new IpLine
                    {
                        LineCode = line.MaChuyen ?? 0,
                        Ip = "0.0.0.0"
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

        [HttpPut]
        public async Task<IActionResult> Update([FromBody] IpLineDto ipLineDto)
        {
            var ipLine = await _ipLineService.GetIpLine(ipLineDto.LineCode);
            var oldIpLine = await _ipLineService.GetIpLine(ipLineDto.Ip);
            if (ipLine == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Ip line not found";
                return NotFound(_responseDto);
            }
            if (oldIpLine != null)
            {
                oldIpLine.Ip = "0.0.0.0";
                _ipLineService.Update(oldIpLine);
            }
            ipLine.Ip = ipLineDto.Ip;
            _ipLineService.Update(ipLine);
            if(await _userService.SaveAllChange())
            {
                _responseDto.Message = "Update successful";
                return Ok(_responseDto);
            }
            _responseDto.IsSuccess = false;
            _responseDto.Message = "Error while updating";
            return BadRequest(_responseDto);
        }

        [HttpDelete("{lineCode}")]
        public async Task<IActionResult> Delete(int lineCode)
        {
            var ipLine = await _ipLineService.GetIpLine(lineCode);
            if (ipLine == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Ip line not found";
                return NotFound(_responseDto);
            }
            _ipLineService.Delete(ipLine);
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
