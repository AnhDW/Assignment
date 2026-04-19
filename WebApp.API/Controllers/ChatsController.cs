using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Xml.Serialization;
using WebApp.API.Dtos;
using WebApp.API.Entities;
using WebApp.API.Extensions;
using WebApp.API.Helpers;
using WebApp.API.Services.IServices;

namespace WebApp.API.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class ChatsController : ControllerBase
    {
        private readonly IChatService _chatService;
        private readonly IUserService _userService;
        private readonly IMapper _mapper;
        protected ResponseDto _responseDto;
        public ChatsController(IChatService chatService, IMapper mapper, IUserService userService)
        {
            _chatService = chatService;
            _mapper = mapper;
            _responseDto = new ResponseDto();
            _userService = userService;
        }

        [HttpGet]
        public async Task<IActionResult> GetMessageForUser([FromQuery]ChatParams chatParams)
        {
            chatParams.UserId = User.GetUserId();
            var messages = await _chatService.GetChats(chatParams);

            Response.AddPaginationHeader(new PaginationHeader(messages.CurrentPage, messages.PageSize, messages.TotalCount, messages.TotalPages));
            _responseDto.Result = messages;

            return Ok(_responseDto);
        }



        [HttpGet("thread/{userId}")]
        public async Task<ActionResult<IEnumerable<ChatDto>>> GetMessageThread(string userId)
        {
            var currentUserId = User.GetUserId();

            _responseDto.Result = await _chatService.GetChatsThread(currentUserId, userId);
            return Ok(_responseDto);
        }

        [HttpPost]
        public async Task<ActionResult<ChatDto>> CreateMessage(CreateMessageDto createMessageDto)
        {
            var currentUserId = User.GetUserId();
            if (currentUserId == createMessageDto.RecipientUserId) 
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "You cannot sent message to yourself";
                return BadRequest(_responseDto); 
            }
            var sender = await _userService.GetUserById(currentUserId);
            var receiver = await _userService.GetUserById(createMessageDto.RecipientUserId);

            if (receiver == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "This user not found";
                return NotFound(_responseDto);
            }

            var chat = new Chat
            {
                Sender = sender,
                SenderName = sender.FullName,
                Receiver = receiver,
                ReceiverName = receiver.FullName,
                Content = createMessageDto.Content,
            };

            _chatService.AddChat(chat);

            if (await _userService.SaveAllChange())
            {
                _responseDto.IsSuccess = true;
                _responseDto.Message = "Sent message successful";
                return Ok(_responseDto);
            }

            _responseDto.Message = "Failed to sent message";
            return BadRequest(_responseDto);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteMessage(int id)
        {
            var currentUserId = User.GetUserId();
            var message = await _chatService.GetChat(id);
            if (message == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Message not found";
                return NotFound(_responseDto);
            }
            if (message.SenderId != currentUserId && message.ReceiverId != currentUserId)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "You do not have permission to delete this message";
                return Unauthorized(_responseDto);
            }

            if (message.SenderId == currentUserId) message.SenderDeleted = true;
            if (message.ReceiverId == currentUserId) message.RecipientDeleted = true;

            if (message.SenderDeleted && message.RecipientDeleted)
            {
                _chatService.DeleteChat(id);
            }

            if (await _userService.SaveAllChange())
            {
                _responseDto.Message = "Delete message successful";
                return Ok(_responseDto);
            }

            _responseDto.IsSuccess = false;
            _responseDto.Message = "Problem deleting message";
            return BadRequest(_responseDto);
        }
    }
}
