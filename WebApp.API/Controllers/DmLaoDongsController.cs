using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebApp.API.Dtos;
using WebApp.API.Dtos_HiPro;
using WebApp.API.Service_HiPro.IService_HiPro;

namespace WebApp.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DmLaoDongsController : ControllerBase
    {
        private readonly IDmLaoDongService _dmLaoDongService;
        private readonly IDmChuyenService _dmChuyenService;
        private readonly IMapper _mapper;
        protected ResponseDto _responseDto;

        public DmLaoDongsController(IDmLaoDongService dmLaoDongService, IMapper mapper, IDmChuyenService dmChuyenService)
        {
            _dmLaoDongService = dmLaoDongService;
            _responseDto = new ResponseDto();
            _mapper = mapper;
            _dmChuyenService = dmChuyenService;
        }

        [HttpGet("get-by-user-code/{userCode}")]
        public async Task<IActionResult> GetByUserCode(string userCode)
        {
            var user = await _dmLaoDongService.GetLaoDongByCode(userCode);
            if(user == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Không tìm thấy lao động";
                return NotFound(_responseDto);
            }
            string tenChuyen = "";
            if (user.Chuyen != null)
            {
                var chuyen = await _dmChuyenService.GetChuyen(user.Chuyen.ToString());
                tenChuyen = chuyen.TenChuyen.Trim();
            }
            _responseDto.Result = new { user = _mapper.Map<DmLaoDongDto>(user), tenChuyen };
            return Ok(_responseDto);
        }

    }
}
