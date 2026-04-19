using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebApp.API.Dtos;
using WebApp.API.Extensions;
using WebApp.API.Helpers;
using WebApp.API.Services.IServices;

namespace WebApp.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LogsController : ControllerBase
    {
        private readonly ILogService _logService;
        private readonly IMapper _mapper;
        protected ResponseDto _responseDto;

        public LogsController(ILogService logService, IMapper mapper)
        {
            _logService = logService;
            _mapper = mapper;
            _responseDto = new ResponseDto();
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] LogParams logParams)
        {
            var logs = await _logService.GetLogs(logParams);
            
            Response.AddPaginationHeader(new PaginationHeader(
                logs.CurrentPage, logs.PageSize, logs.TotalCount, logs.TotalPages));

            _responseDto.Result = logs;
            return Ok(_responseDto);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(long id)
        {
            var log = await _logService.GetLog(id);
            if(log == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Log not found";
                return NotFound(_responseDto);
            }

            _responseDto.Result = log;
            return Ok(_responseDto);
        }

        [HttpGet("by-user")]
        public async Task<IActionResult> GetByUser([FromQuery] LogParams logParams)
        {
            var logs = await _logService.GetLogs(logParams);

            Response.AddPaginationHeader(new PaginationHeader(
                logs.CurrentPage, logs.PageSize, logs.TotalCount, logs.TotalPages));

            _responseDto.Result = logs;
            return Ok(_responseDto);
        }

    }
}
