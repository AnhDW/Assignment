using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebApp.API.Dtos;
using WebApp.API.Entities;
using WebApp.API.Services.IServices;

namespace WebApp.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class JobsController : ControllerBase
    {
        private readonly IJobService _jobService;
        private readonly IUserService _userService;
        private readonly IMapper _mapper;
        protected ResponseDto _responseDto;

        public JobsController(IJobService jobService, IMapper mapper, IUserService userService)
        {
            _jobService = jobService;
            _mapper = mapper;
            _responseDto = new ResponseDto();
            _userService = userService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var jobs = await _jobService.GetJobs();

            _responseDto.Result = jobs;
            return Ok(_responseDto);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var job = await _jobService.GetJob(id);
            if(job == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Not found";
                return NotFound(_responseDto);
            }

            _responseDto.Result = job;
            return Ok(_responseDto);
        }

        [HttpPost]
        public async Task<IActionResult> Add([FromBody] JobDto jobDto)
        {
            if(await _jobService.CheckNameJob(jobDto.Name))
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "This job has existed";
                return BadRequest(_responseDto);
            }

            _jobService.AddJob(_mapper.Map<Job>(jobDto));
            if(await _userService.SaveAllChange())
            {

            }


            _responseDto.IsSuccess = false;
            _responseDto.Message = "This job has existed";
            return BadRequest(_responseDto);
        }
    }
}
