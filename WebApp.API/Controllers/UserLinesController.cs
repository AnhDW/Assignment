using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebApp.API.Dtos;
using WebApp.API.Entities;
using WebApp.API.Extensions;
using WebApp.API.Helpers;
using WebApp.API.Service_HiPro.IService_HiPro;
using WebApp.API.Services.IServices;

namespace WebApp.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserLinesController : ControllerBase
    {
        private readonly IUserLineService _userLineService;
        private readonly IDmChuyenService _dmChuyenService;
        private readonly IUserService _userService;
        private readonly IDmChuyenService _chuyenService;
        private readonly INvSoDoChuyenTramLaoDongService _sdcTLdService;
        private readonly IMapper _mapper;
        protected ResponseDto _responseDto;

        public UserLinesController(IUserLineService userLineService, IMapper mapper, INvSoDoChuyenTramLaoDongService sdcTLdService, IDmChuyenService chuyenService, IUserService userService, IDmChuyenService dmChuyenService)
        {
            _userLineService = userLineService;
            _mapper = mapper;
            _responseDto = new ResponseDto();
            _sdcTLdService = sdcTLdService;
            _chuyenService = chuyenService;
            _userService = userService;
            _dmChuyenService = dmChuyenService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] UserLineParams userLineParams)
        {
            var userLines = await _userLineService.GetUserLines(userLineParams);
            if (userLines == null)
            {
                return NoContent();
            }
            Response.AddPaginationHeader(new PaginationHeader(userLines.CurrentPage, userLines.PageSize, userLines.TotalCount, userLines.TotalPages));
            
            _responseDto.Result = userLines;
            return Ok(_responseDto);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetUserLine(int id)
        {
            var userLine = await _userLineService.GetUserLine(id);
            if (userLine == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "User line not found";
                return NotFound(_responseDto);
            }

            _responseDto.Result = userLine;
            return Ok(_responseDto);
        }

        [HttpPost]
        public async Task<IActionResult> AddUserLine([FromBody] UserLineDto userLineDto)
        {
            var userLine = await _userLineService.GetUserLine(userLineDto.UserCode, userLineDto.LineCode);
            if(userLine != null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "This user line already exists";
                return BadRequest(_responseDto);
            }
            _userLineService.Add(_mapper.Map<UserLine>(userLineDto));
            if(await _userService.SaveAllChange())
            {
                _responseDto.Message = "Add successful";
                return Ok(_responseDto);
            }
            
            _responseDto.IsSuccess = false;
            _responseDto.Message = "Error while adding";
            return BadRequest(_responseDto);
        }

        [HttpPost("admin/{userCode}")]
        public async Task<IActionResult> AddUserLineAdmin(string userCode)
        {
            var line = await _chuyenService.GetChuyens();
            var lineCodes = line.Select(x=>x.MaChuyen).Distinct().ToList();
            var user = await _userService.GetUserByCode(userCode);
            if (user == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "user not found";
                return NotFound(_responseDto);
            }
            
            foreach(var item in lineCodes)
            {
                var userLine = await _userLineService.GetUserLine(userCode, item);

                if (userLine != null)
                {
                    continue;
                }
                _userLineService.Add(new UserLine
                {
                    LineCode = item,
                    UserCode = userCode
                });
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

        [HttpPost("refresh")]
        public async Task<IActionResult> AddUserLines()
        {
            var sdcTLd = await _sdcTLdService.GetAll();
            var userLines = sdcTLd.Select(x => new 
            {
                UserCode = x.LaoDongNavigation!.SoThe,
                LineCode = x.TramNavigation!.SoDoChuyenNavigation!.ChuyenNavigation!.MaChuyen
            }).OrderBy(x => x.LineCode).ThenBy(x => x.UserCode).Distinct().ToList();

            foreach(var item in userLines)
            {
                var check = _userLineService.GetUserLine(item.UserCode!, item.LineCode);
                if(check == null)
                {
                    _userLineService.Add(new UserLine
                    {
                        UserCode = item.UserCode!,
                        LineCode = item.LineCode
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
        public async Task<IActionResult> UpdateUserLine(UserLineDto userLineDto)
        {
            var userLine = await _userLineService.GetUserLine(userLineDto.Id);
            if (userLine == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "User line not found";
                return NotFound(_responseDto);
            }
            _userLineService.Update(_mapper.Map<UserLine>(userLineDto));
            if (await _userService.SaveAllChange())
            {
                _responseDto.Message = "Update successful";
                return Ok(_responseDto);
            }

            _responseDto.IsSuccess = false;
            _responseDto.Message = "Error while updating";
            return BadRequest(_responseDto);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUserLine(int id)
        {
            var userLine = await _userLineService.GetUserLine(id);
            if (userLine == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "User line not found";
                return NotFound(_responseDto);
            }
            _userLineService.Delete(id);
            if (await _userService.SaveAllChange())
            {
                _responseDto.Message = "Delete successful";
                return Ok(_responseDto);
            }

            _responseDto.IsSuccess = false;
            _responseDto.Message = "Error while deleting";
            return BadRequest(_responseDto);
        }

        [HttpDelete("delete-by-user/{userCode}")]
        public async Task<IActionResult> DeleteUserLine(string userCode)
        {
            var userLines = await _userLineService.GetUserLines(userCode);
            if (userLines == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "User line not found";
                return NotFound(_responseDto);
            }
            foreach (var userLine in userLines)
            {
                _userLineService.Delete(userLine.Id);
            }
            if (await _userService.SaveAllChange())
            {
                _responseDto.Message = "Delete successful";
                return Ok(_responseDto);
            }

            _responseDto.IsSuccess = false;
            _responseDto.Message = "Error while deleting";
            return BadRequest(_responseDto);
        }

        [HttpPost("all-line")]
        public async Task<IActionResult> AddAllLine([FromBody] List<string> userCodes)
        {
            var lines = await _dmChuyenService.GetChuyens();

            foreach (var line in lines)
            {
                foreach (var userCode in userCodes)
                {
                    if(!await _userLineService.CheckUserLine(userCode, line.MaChuyen))
                    {
                        _userLineService.Add(new UserLine { LineCode = line.MaChuyen, UserCode = userCode });
                    }
                }
            }

            if(await _userService.SaveAllChange() )
            {
                _responseDto.Message = "Add successful";
                return Ok(_responseDto);
            }
            _responseDto.IsSuccess = false;
            _responseDto.Message = "Error";
            return BadRequest(_responseDto);
        }
        [HttpPost("add-line-for-list-user/{lineCode}")]
        public async Task<IActionResult> AddAllLine([FromBody] List<string> userCodes, int lineCode)
        {

            foreach (var userCode in userCodes)
            {
                if (!await _userLineService.CheckUserLine(userCode, lineCode))
                {
                    _userLineService.Add(new UserLine { LineCode = lineCode, UserCode = userCode });
                }
            }

            if (await _userService.SaveAllChange())
            {
                _responseDto.Message = "Add successful";
                return Ok(_responseDto);
            }
            _responseDto.IsSuccess = false;
            _responseDto.Message = "Error";
            return BadRequest(_responseDto);
        }
        [HttpPost("add-list-line-for-user/{userCode}")]
        public async Task<IActionResult> AddListLine([FromBody] List<int> lineCodes, string userCode)
        {

            foreach (var lineCode in lineCodes)
            {
                if (!await _userLineService.CheckUserLine(userCode, lineCode))
                {
                    _userLineService.Add(new UserLine { LineCode = lineCode, UserCode = userCode });
                }
            }

            if (await _userService.SaveAllChange())
            {
                _responseDto.Message = "Add successful";
                return Ok(_responseDto);
            }
            _responseDto.IsSuccess = false;
            _responseDto.Message = "Error";
            return BadRequest(_responseDto);
        }

        [HttpPut("update-lines-for-user/{userCode}")]
        public async Task<IActionResult> UpdateLinesForUsers(string userCode, [FromBody]List<int> lineCodes)
        {
            var lineCodesByUser = await _userLineService.GetLineCodesByUser(userCode);
            var addLineCodes = lineCodes.Except(lineCodesByUser).ToList();
            var delLineCodes = lineCodesByUser.Except(lineCodes).ToList();
            var delUserLine = await _userLineService.GetUserLines(userCode, delLineCodes);
            foreach (var lineCode in addLineCodes)
            {
                _userLineService.Add(new UserLine { LineCode = lineCode, UserCode = userCode });
            }
            foreach (var userLine in delUserLine)
            {
                _userLineService.Delete(userLine);
            }
            if (await _userService.SaveAllChange())
            {
                _responseDto.Message = $"Add {addLineCodes.Count()}, Del {delLineCodes.Count()}";
                return Ok(_responseDto);
            }
            _responseDto.IsSuccess = false;
            _responseDto.Message = "Error";
            return BadRequest(_responseDto);
        }
    }
}
