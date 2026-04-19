using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebApp.API.Dtos;
using WebApp.API.Entities;
using WebApp.API.Extensions;
using WebApp.API.Helpers;
using WebApp.API.Service_HiPro;
using WebApp.API.Service_HiPro.IService_HiPro;

namespace WebApp.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NvSoDoChuyenTramsController : ControllerBase
    {
        private readonly INvSoDoChuyenTramService _nvSoDoChuyenTramService;
        private readonly IMapper _mapper;
        protected ResponseDto _responseDto;

        public NvSoDoChuyenTramsController(INvSoDoChuyenTramService nvSoDoChuyenTramService, IMapper mapper)
        {
            _nvSoDoChuyenTramService = nvSoDoChuyenTramService;
            _mapper = mapper;
            _responseDto = new ResponseDto();
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] NvSoDoChuyenTramParams nvSoDoChuyenTramParams)
        {
            var nvSoDoChuyenTrams = await _nvSoDoChuyenTramService.GetAll(nvSoDoChuyenTramParams);

            Response.AddPaginationHeader(new PaginationHeader(
                nvSoDoChuyenTrams.CurrentPage, nvSoDoChuyenTrams.PageSize, nvSoDoChuyenTrams.TotalCount, nvSoDoChuyenTrams.TotalPages));
            List<Assignment> assignments = new List<Assignment>();
            foreach(var nvSoDoChuyenTram in nvSoDoChuyenTrams)
            {
                foreach (var congDoan in nvSoDoChuyenTram.NvSoDoChuyenTramCongDoans)
                {
                    foreach (var laoDong in nvSoDoChuyenTram.NvSoDoChuyenTramLaoDongs)
                    {
                        assignments.Add(new Assignment
                        {
                            SdcId = nvSoDoChuyenTram.SoDoChuyen.ToString(),
                            MaSanPham = nvSoDoChuyenTram.SoDoChuyenNavigation!.QuiTrinhNavigation!.SanPhamNavigation!.MaSanPham!,
                            SoPhieu = nvSoDoChuyenTram.SoDoChuyenNavigation!.SoPhieu!,
                            MaChuyen = nvSoDoChuyenTram.SoDoChuyenNavigation.ChuyenNavigation!.MaChuyen,
                            TenTram = nvSoDoChuyenTram.TenTram!,
                            MaCongDoan = congDoan.CongDoanChuanNavigation!.MaCongDoan!,
                            SoThe = laoDong.LaoDongNavigation!.SoThe!,
                            ThoiGian = congDoan.ThoiGian,
                            ThoiGianSauTach = congDoan.ThoiGian
                        });
                    }
                }
            }

            _responseDto.Result = assignments;
            return Ok(_responseDto);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(string id)
        {
            var nvSoDoChuyenTram = await _nvSoDoChuyenTramService.Get(id);

            if (nvSoDoChuyenTram == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "SDC_T not found";
                return NotFound(_responseDto);
            }

            _responseDto.Result = nvSoDoChuyenTram;
            return Ok(_responseDto);
        }
    }
}
