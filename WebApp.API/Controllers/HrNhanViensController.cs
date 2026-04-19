using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebApp.API.Dtos;
using WebApp.API.Service_HiTimeSheet.IService_HiTimeSheet;

namespace WebApp.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HrNhanViensController : ControllerBase
    {
        private readonly IHrNhanVienService _hrNhanVienService;
        protected ResponseDto _responseDto;

        public HrNhanViensController(IHrNhanVienService hrNhanVienService)
        {
            _hrNhanVienService = hrNhanVienService;
            _responseDto = new ResponseDto();
        }
        [HttpPut("set-leader")]
        public async Task<IActionResult> SetLeader([FromBody] List<string> userCodes)
        {
            if(await _hrNhanVienService.SetLeader(userCodes))
            {
                _responseDto.Message = "Cập nhật thành công";
                return Ok(_responseDto);
            }
            _responseDto.IsSuccess = false;
            _responseDto.Message = "Lỗi trong quá trình cập nhật";
            return BadRequest(_responseDto);
        }

        [HttpPut("2")]
        public async Task<IActionResult> SetLeader2([FromBody] List<string> userCodes)
        {
            var users = await _hrNhanVienService.GetByUserCodes(userCodes);
            foreach (var user in users)
            {
                user.ToTruong = true;
                _hrNhanVienService.Update(user);
            }

            if(await _hrNhanVienService.SaveAllChange())
            {

            _responseDto.Result = users;
            _responseDto.Message = "Cập nhật thành công";
            return Ok(_responseDto);
            }

            _responseDto.IsSuccess = false;
            _responseDto.Message = "Lỗi trong quá trình cập nhật";
            return BadRequest(_responseDto);
        }
    }
}
