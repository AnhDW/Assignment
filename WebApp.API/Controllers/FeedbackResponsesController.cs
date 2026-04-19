using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApp.API.Dtos;
using WebApp.API.Entities;
using WebApp.API.Extensions;
using WebApp.API.Helpers;
using WebApp.API.Services;
using WebApp.API.Services.IServices;

namespace WebApp.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FeedbackResponsesController : ControllerBase
    {
        private readonly IFeedbackResponseService _feedbackResponseService;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IFeedbackService _feedbackService;
        private readonly IUserService _userService;
        private readonly IMapper _mapper;
        protected ResponseDto _responseDto;

        public FeedbackResponsesController(IFeedbackResponseService feedbackResponseService, IUserService userService, IMapper mapper, IFeedbackService feedbackService, UserManager<ApplicationUser> userManager)
        {
            _feedbackResponseService = feedbackResponseService;
            _userService = userService;
            _mapper = mapper;
            _responseDto = new ResponseDto();
            _feedbackService = feedbackService;
            _userManager = userManager;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] FeedbackResponseParams feedbackResponseParams)
        {
            var feedbackResponses = await _feedbackResponseService.GetFeedbackResponses(feedbackResponseParams);
            Response.AddPaginationHeader(
                new PaginationHeader(feedbackResponses.CurrentPage, feedbackResponses.PageSize, feedbackResponses.TotalCount, feedbackResponses.TotalPages));

            _responseDto.Result = feedbackResponses;
            return Ok(_responseDto);
        }

        [HttpGet("feedback/{parentResponseId}")]
        public async Task<IActionResult> GetAll(int parentResponseId, [FromQuery] ChildrenFeedbackResponseParams childrenFeedbackResponseParams)
        {
            var feedbackResponses = await _feedbackResponseService.GetChildrenFeedbackResponses(parentResponseId, childrenFeedbackResponseParams);
            
            Response.AddPaginationHeader(
                new PaginationHeader(feedbackResponses.CurrentPage, feedbackResponses.PageSize, feedbackResponses.TotalCount, feedbackResponses.TotalPages));

            _responseDto.Result = feedbackResponses;
            return Ok(_responseDto);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var feedbackResponse = await _feedbackResponseService.GetFeedbackResponse(id);
            if (feedbackResponse == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "feedback not found";
                return NotFound(_responseDto);
            }

            _responseDto.Result = _mapper.Map<FeedbackResponseDto>(feedbackResponse);
            return Ok(_responseDto);
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Add(FeedbackResponseDto feedbackResponseDto)
        {
            var user = await _userService.GetUserById(User.GetUserId());

            if (user == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "You need to log in to use this feature";
                return NotFound(_responseDto);
            }
            var isAdminRole = await _userManager.IsInRoleAsync(user, "ADMIN");
            var isLeaderRole = await _userManager.IsInRoleAsync(user, "LEADER");
            if (isAdminRole)
            {
                feedbackResponseDto.IsAdminResponse = true;
            }
            if (isLeaderRole)
            {
                feedbackResponseDto.IsLeaderResponse = true;
            }

            feedbackResponseDto.UserId = user.Id;
            _feedbackResponseService.Add(_mapper.Map<FeedbackResponse>(feedbackResponseDto));
            if (await _userService.SaveAllChange())
            {
                _responseDto.Message = "Add successful";
                return Ok(_responseDto);
            }

            _responseDto.IsSuccess = false;
            _responseDto.Message = "Error when feedback";
            return BadRequest(_responseDto);
        }

        [Authorize]
        [HttpPut]
        public async Task<IActionResult> Update(FeedbackResponseDto feedbackResponseDto)
        {
            var feedbackResponse = await _feedbackResponseService.GetFeedbackResponse(feedbackResponseDto.Id);
            var user = await _userService.GetUserById(User.GetUserId());
            if (feedbackResponse == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "feedback not found";
                return NotFound(_responseDto);
            }
            if (user == null || user.Id != feedbackResponse.UserId)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "You need to log in to use this feature";
                return NotFound(_responseDto);
            }

            feedbackResponse.IsEdit = true;
            feedbackResponse.Content = feedbackResponseDto.Content;
            _feedbackResponseService.Update(feedbackResponse);
            if (await _userService.SaveAllChange())
            {
                _responseDto.Message = "Update successful";
                return Ok(_responseDto);
            }

            _responseDto.IsSuccess = false;
            _responseDto.Message = "Error when update";
            return BadRequest(_responseDto);
        }

        [Authorize]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var feedbackResponse = await _feedbackResponseService.GetFeedbackResponse(id);
            var user = await _userService.GetUserById(User.GetUserId());
            if (feedbackResponse == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "feedback not found";
                return NotFound(_responseDto);
            }
            if (user == null || user.Id != feedbackResponse.UserId)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "You need to log in to use this feature";
                return NotFound(_responseDto);
            }

            _feedbackResponseService.Delete(feedbackResponse.Id);
            if (await _userService.SaveAllChange())
            {
                _responseDto.Message = "Delete successful";
                return Ok(_responseDto);
            }

            _responseDto.IsSuccess = false;
            _responseDto.Message = "Error when delete";
            return BadRequest(_responseDto);
        }
    }
}
