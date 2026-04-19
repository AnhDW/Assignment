using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApp.API.Dtos;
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
    public class FeedbacksController : ControllerBase
    {
        private readonly IFeedbackService _feedbackService;
        private readonly IFeedbackResponseService _feedbackResponseService;
        private readonly IUserService _userService;
        private readonly IMapper _mapper;
        private readonly INvSoDoChuyenTramLaoDongService _sdcTLdService;
        protected ResponseDto _responseDto;

        public FeedbacksController(IFeedbackService feedbackService, IUserService userService, IMapper mapper, INvSoDoChuyenTramLaoDongService sdcTLdService, IFeedbackResponseService feedbackResponseService)
        {
            _feedbackService = feedbackService;
            _userService = userService;
            _mapper = mapper;
            _responseDto = new ResponseDto();
            _sdcTLdService = sdcTLdService;
            _feedbackResponseService = feedbackResponseService;
        }

        [Authorize(Policy = "AdminPolicy")]
        [HttpGet("admin")]
        public async Task<IActionResult> GetAll([FromQuery] FeedbackParams feedbackParams)
        {
            var feedbacks = await _feedbackService.GetFeedbacks(feedbackParams);

            Response.AddPaginationHeader(
                new PaginationHeader(feedbacks.CurrentPage, feedbacks.PageSize, feedbacks.TotalCount, feedbacks.TotalPages));
            
            foreach (var feedback in feedbacks)
            {
                var feedbackResponses = await _feedbackResponseService.GetFeedbackResponsesByFeedback(feedback.Id);
                var adminResponse = feedbackResponses.Where(x => x.IsAdminResponse);
                var leaderResponse = feedbackResponses.Where(x => x.IsLeaderResponse);
                feedback.AdminResponse = _mapper.Map<FeedbackResponseDto>(adminResponse.OrderByDescending(x => x.CreateAt).FirstOrDefault());
                feedback.LeaderResponse = _mapper.Map<FeedbackResponseDto>(leaderResponse.OrderByDescending(x => x.CreateAt).FirstOrDefault());
            }

            _responseDto.Result = feedbacks;
            return Ok(_responseDto);
        }

        [Authorize(Policy = "LeaderPolicy")]
        [HttpGet("leader")]
        public async Task<IActionResult> GetLeaderFeedbacks([FromQuery] FeedbackParams feedbackParams)
        {
            var user = await _userService.GetUserById(User.GetUserId());
            var sdcTLd = await _sdcTLdService.GetAll(user.Code!);
            var maChuyens = sdcTLd
                .Where(x => x.TramNavigation != null
                && x.TramNavigation.SoDoChuyenNavigation != null
                && x.TramNavigation.SoDoChuyenNavigation.ChuyenNavigation != null)
                .Select(x => x.TramNavigation!.SoDoChuyenNavigation!.ChuyenNavigation!.MaChuyen)
                .Distinct()
                .ToList();

            var codes = await _sdcTLdService.GetUserByChuyen(maChuyens);

            var userIds = await _userService.GetUserIdsByCodes(codes);

            var feedbacks = await _feedbackService.GetFeedbacksByUserIds(maChuyens, userIds, feedbackParams);
            
            Response.AddPaginationHeader(
                new PaginationHeader(feedbacks.CurrentPage, feedbacks.PageSize, feedbacks.TotalCount, feedbacks.TotalPages));

            foreach (var feedback in feedbacks)
            {
                var feedbackResponses = await _feedbackResponseService.GetFeedbackResponsesByFeedback(feedback.Id);
                var adminResponse = feedbackResponses.Where(x => x.IsAdminResponse);
                var leaderResponse = feedbackResponses.Where(x => x.IsLeaderResponse);
                feedback.AdminResponse = _mapper.Map<FeedbackResponseDto>(adminResponse.OrderByDescending(x => x.CreateAt).FirstOrDefault());
                feedback.LeaderResponse = _mapper.Map<FeedbackResponseDto>(leaderResponse.OrderByDescending(x => x.CreateAt).FirstOrDefault());
            }
            
            _responseDto.Result = feedbacks;
            return Ok(_responseDto);
        }

        //[Authorize(Policy = "MemberPolicy")]
        [HttpGet("member")]
        public async Task<IActionResult> GetMemberFeedbacks([FromQuery] FeedbackParams feedbackParams)
        {
            var feedbacks = await _feedbackService.GetFeedbacksByUserId(User.GetUserId(), feedbackParams);

            Response.AddPaginationHeader(
                new PaginationHeader(feedbacks.CurrentPage, feedbacks.PageSize, feedbacks.TotalCount, feedbacks.TotalPages));

            foreach (var feedback in feedbacks)
            {
                var feedbackResponses = await _feedbackResponseService.GetFeedbackResponsesByFeedback(feedback.Id);
                var adminResponse = feedbackResponses.Where(x => x.IsAdminResponse);
                var leaderResponse = feedbackResponses.Where(x => x.IsLeaderResponse);
                feedback.AdminResponse = _mapper.Map<FeedbackResponseDto>(adminResponse.OrderByDescending(x => x.CreateAt).FirstOrDefault());
                feedback.LeaderResponse = _mapper.Map<FeedbackResponseDto>(leaderResponse.OrderByDescending(x => x.CreateAt).FirstOrDefault());
            }

            _responseDto.Result = feedbacks;
            return Ok(_responseDto);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var feedback = await _feedbackService.GetFeedback(id);
            if (feedback == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "feedback not found";
                return NotFound(_responseDto);
            }
            var feedbackDto = _mapper.Map<FeedbackDto>(feedback);
            feedbackDto.User = _mapper.Map<UserDto>(await _userService.GetUserById(feedback.UserId));
            _responseDto.Result = feedbackDto;
            return Ok(_responseDto);
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Add(FeedbackDto feedbackDto)
        {
            var user = await _userService.GetUserById(User.GetUserId());
            if (user == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "You need to log in to use this feature";
                return NotFound(_responseDto);
            }
            feedbackDto.UserId = user.Id;
            _feedbackService.Add(_mapper.Map<Feedback>(feedbackDto));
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
        public async Task<IActionResult> Update(FeedbackDto feedbackDto)
        {
            var feedback = await _feedbackService.GetFeedback(feedbackDto.Id);
            var user = await _userService.GetUserById(User.GetUserId());
            if (feedback == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "feedback not found";
                return NotFound(_responseDto);
            }
            if (user == null || user.Id != feedback.UserId)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "You need to log in to use this feature";
                return NotFound(_responseDto);
            }

            feedback.IsEdit = true;
            feedback.Content = feedbackDto.Content;
            _feedbackService.Update(feedback);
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
            var feedback = await _feedbackService.GetFeedback(id);
            var user = await _userService.GetUserById(User.GetUserId());
            if (feedback == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "feedback not found";
                return NotFound(_responseDto);
            }
            if (user == null || user.Id != feedback.UserId)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "You need to log in to use this feature";
                return NotFound(_responseDto);
            }

            _feedbackService.Delete(feedback.Id);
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
