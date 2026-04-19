using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebApp.API.Data;
using WebApp.API.Dtos;
using WebApp.API.Dtos_HiPro;
using WebApp.API.Entities;
using WebApp.API.Entities_HiPro;
using WebApp.API.Extensions;
using WebApp.API.Helpers;
using WebApp.API.Service_HiPro.IService_HiPro;
using WebApp.API.Services.IServices;

namespace WebApp.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    public class LineDiagramsController : ControllerBase
    {
        private readonly ILineDiagramService _lineDiagramService;
        private readonly IUserService _userService;
        private readonly IUserLineService _userLineService;
        private readonly INvSoDoChuyenService _nvSoDoChuyenService;
        private readonly IDmChuyenService _dmChuyenService;
        private readonly IMapper _mapper;
        protected ResponseDto _responseDto;
        private static readonly SemaphoreSlim Semaphore = new SemaphoreSlim(1, 1);


        public LineDiagramsController(ILineDiagramService lineDiagramService, IMapper mapper, INvSoDoChuyenService nvSoDoChuyenService, IDmChuyenService dmChuyenService, IUserService userService, IUserLineService userLineService)
        {
            _lineDiagramService = lineDiagramService;
            _mapper = mapper;
            _responseDto = new ResponseDto();
            _nvSoDoChuyenService = nvSoDoChuyenService;
            _dmChuyenService = dmChuyenService;
            _userService = userService;
            _userLineService = userLineService;
        }

        [Authorize(Policy = "AdminPolicy")]
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery]LineDiagramParams lineDiagramParams)
        {
            var user = await _userService.GetUserById(User.GetUserId());
            //var user = await _userService.GetUserById("e327694f-8e50-45bd-a9bd-3b6ddfd288eb");//tài khoản '00000'
            var userLines = await _userLineService.GetUserLines(user.Code!);
            
            if (userLines == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Bạn chưa được phân công trong bất cứ sơ đồ chuyền nào";
                return BadRequest(_responseDto);
            }

            var lineCodes = userLines.Select(x => x.LineCode).ToList();
            var lineDiagrams = await _lineDiagramService.GetLineDiagrams(lineCodes, lineDiagramParams);
            Response.AddPaginationHeader(
                new PaginationHeader(lineDiagrams.CurrentPage, lineDiagrams.PageSize, lineDiagrams.TotalCount, lineDiagrams.TotalPages));
            
            foreach(var item in lineDiagrams)
            {
                item.Chuyen = _mapper.Map<DmChuyenDto>(await _dmChuyenService.GetChuyen(item.ChuyenId));
                var cdc = await _nvSoDoChuyenService.Get(item.SoDoChuyenId);
                if (cdc == null)
                {
                    _lineDiagramService.Delete(item.Id);
                }
                else
                {
                    item.SoDoChuyen = cdc;
                }
            }
            if(await _userService.SaveAllChange())
            {
                _responseDto.Message = "delete line diagram that does not exist";
                _responseDto.Result = lineDiagrams;
                return Ok(_responseDto);
            }
            _responseDto.Result = lineDiagrams;
            return Ok(_responseDto);
        }
        
        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var lineDiagram = await _lineDiagramService.GetLineDiagram(id);

            if(lineDiagram == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Line diagram not found";
                return Ok(_responseDto);
            }

            _responseDto.Result = lineDiagram;
            return Ok(_responseDto);
        }

        [HttpPost("refresh")]
        public async Task<IActionResult> RefreshAll2()
        {
            var lineDiagrams = await _lineDiagramService.GetListLineDiagram();
            var soPhieu1 = await _nvSoDoChuyenService.GetSoPhieu();
            var soPhieu2 = lineDiagrams.Select(x => x.SoPhieu);
            var soPhieuThem = soPhieu1.Except(soPhieu2).ToList();
            var soPhieuBot = soPhieu2.Except(soPhieu1).ToList();
            var nvSoDoChuyens = await _nvSoDoChuyenService.GetAll(soPhieuThem);
            foreach (var nvSoDoChuyen in nvSoDoChuyens)
            {
                var chuyen = await _dmChuyenService.GetChuyen(nvSoDoChuyen.Chuyen.ToString());
                var sanPham = nvSoDoChuyen.QuiTrinhNavigation.SanPhamNavigation;
                _lineDiagramService.Add(new LineDiagram
                {
                    ChuyenId = nvSoDoChuyen.Chuyen.ToString()!,
                    MaChuyen = chuyen.MaChuyen,
                    MaSanPham = sanPham == null ? null : sanPham.MaSanPham,
                    TenChuyen = chuyen.TenChuyen!,
                    SoDoChuyenId = nvSoDoChuyen.Oid.ToString(),
                    SoPhieu = nvSoDoChuyen.SoPhieu!,
                });
            }
            foreach(var soPhieu in soPhieuBot)
            {
                var lineDiagram = lineDiagrams.FirstOrDefault(x=>x.SoPhieu==soPhieu);
                _lineDiagramService.Delete(lineDiagram);
            }
            if (await _userService.SaveAllChange())
            {
                _responseDto.Message = $"{soPhieuThem.Count()} sơ đồ chuyền được thêm mới, {soPhieuBot.Count} sơ đồ chuyền bị xóa";
                return Ok(_responseDto);
            }

            _responseDto.IsSuccess = false;
            _responseDto.Message = "There are no new line diagram";
            return BadRequest(_responseDto);
        }

        [HttpPost("refresh/{chuyenId}")]
        public async Task<IActionResult> Refresh(string chuyenId)
        {
            var count = 0;
            var nvSoDoChuyens = await _nvSoDoChuyenService.GetByChuyen(chuyenId);
            if (nvSoDoChuyens == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "SoDoChuyen not found";
                return NotFound(_responseDto);
            }
            foreach (var nvSoDoChuyen in nvSoDoChuyens)
            {
                if (await _lineDiagramService.CheckLineDiagramBySDC(nvSoDoChuyen.Oid.ToString()!))
                {
                    _lineDiagramService.Add(new LineDiagram
                    {
                        ChuyenId = nvSoDoChuyen.Chuyen.ToString()!,
                        SoDoChuyenId = nvSoDoChuyen.Oid.ToString(),
                    });
                    count++;
                }
            }

            if (await _userService.SaveAllChange())
            {
                _responseDto.Message = $"{count} new line diagrams have just been added";
                return Ok(_responseDto);
            }

            _responseDto.IsSuccess = false;
            _responseDto.Message = "There are no new line diagram";
            return BadRequest(_responseDto);

        }

        [HttpPut("{id}")]
        public async Task<IActionResult> SelectSdc(int id)
        {
            var lineDiagram = await _lineDiagramService.GetLineDiagramById(id);
            var user = await _userService.GetUserById(User.GetUserId());
            if (lineDiagram == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Line diagram not found";
                return NotFound(_responseDto);
            }

            var lineDiagrams = await _lineDiagramService.GetLineDiagramByChuyen(lineDiagram.ChuyenId);
            if (lineDiagrams == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Line diagrams not found";
                return NotFound(_responseDto);
            }

            foreach(var item in lineDiagrams)
            {
                if (item.Id == id)
                {
                    item.LastUser = user.FullName + $" ({user.Code})";
                    item.IsActive = true;
                }
                else
                {
                    item.IsActive = false;
                }
                _lineDiagramService.Update(item);
            }

            if(await _userService.SaveAllChange())
            {
                _responseDto.Message = "Select successful";
                return Ok(_responseDto);
            }

            _responseDto.IsSuccess = false;
            _responseDto.Message = "Error when select";
            return BadRequest(_responseDto);

        }
    }
}
