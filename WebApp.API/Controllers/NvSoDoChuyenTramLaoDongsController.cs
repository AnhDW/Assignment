using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebApp.API.Dtos;
using WebApp.API.Dtos_HiPro;
using WebApp.API.Extensions;
using WebApp.API.Helpers;
using WebApp.API.Service_HiPro.IService_HiPro;
using WebApp.API.Services.IServices;

namespace WebApp.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Policy = "LeaderPolicy")]

    public class NvSoDoChuyenTramLaoDongsController : ControllerBase
    {
        private readonly INvSoDoChuyenTramLaoDongService _sdcTLdService;
        private readonly INvSoDoChuyenService _sdcService;
        private readonly IUserLineService _userLineService;
        private readonly ILineDiagramService _lineDiagramService;
        private readonly IUserService _userService;
        private readonly IMapper _mapper;
        protected ResponseDto _responseDto;

        public NvSoDoChuyenTramLaoDongsController(INvSoDoChuyenTramLaoDongService sdcTLdService, IMapper mapper, IUserService userService, ILineDiagramService lineDiagramService, IUserLineService userLineService, INvSoDoChuyenService sdcService)
        {
            _sdcTLdService = sdcTLdService;
            _mapper = mapper;
            _responseDto = new ResponseDto();
            _userService = userService;
            _lineDiagramService = lineDiagramService;
            _userLineService = userLineService;
            _sdcService = sdcService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery]ChuyenByUserParams chuyenByUserParams)
        {
            var user = await _userService.GetUserById(User.GetUserId());
            var userLines = await _userLineService.GetUserLines(user.Code!);
            var lineDiagrams = await _lineDiagramService.GetDiagramIsActiveByLine(userLines.Select(x => x.LineCode).ToList());
            
            var result = new List<ChuyenByUser>();
            var tasks = new List<Task>();
            foreach( var userLine in userLines)
            {
                tasks.Add(Task.Run(async () =>
                {
                    var lineDiagram = lineDiagrams.FirstOrDefault(x => x.MaChuyen == userLine.LineCode);
                    if (lineDiagram != null)
                    {
                        var nvSdc = await _sdcService.GetAsync(lineDiagram!.SoDoChuyenId);
                        result.Add(new ChuyenByUser
                        {
                            SoDoChuyenId = lineDiagram!.SoDoChuyenId,
                            MaChuyen = userLine.LineCode,
                            TenChuyen = lineDiagram.TenChuyen,
                            MaHang = nvSdc == null ? "Not found!!!" : nvSdc.QuiTrinhNavigation!.SanPhamNavigation!.MaSanPham,
                            IsActive = await _lineDiagramService.CheckIsActiveBySDCAsync(lineDiagram.SoDoChuyenId)
                        });
                    }
                    else
                    {
                        result.Add(new ChuyenByUser
                        {
                            SoDoChuyenId = "Không xác định",
                            MaChuyen = userLine.LineCode,
                            TenChuyen = userLine.LineCode < 10 ? "CHUYỀN 0" + userLine.LineCode : "CHUYỀN " + userLine.LineCode,
                            MaHang = "Không xác định",
                            IsActive = false
                        });
                    }
                }));
            }
            await Task.WhenAll(tasks);
            if(chuyenByUserParams.LineCode != null && chuyenByUserParams.LineCode != 0)
            {
                result = result.Where(x => x.MaChuyen == chuyenByUserParams.LineCode).ToList();
            }

            _responseDto.Result = result.OrderBy(x => x.MaChuyen);
            return Ok(_responseDto);
        }
    }
}
