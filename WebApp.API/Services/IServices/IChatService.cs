using WebApp.API.Dtos;
using WebApp.API.Entities;
using WebApp.API.Helpers;

namespace WebApp.API.Services.IServices
{
    public interface IChatService
    {
        Task<PagedList<ChatDto>> GetChats(ChatParams chatParams);
        Task<IEnumerable<ChatDto>> GetChatsThread(string currentUserId, string recipientUserId);
        Task<Chat> GetChatById(int id);
        Task<ChatDto> GetChat(int id);
        void AddChat(Chat chat);
        void Update(Chat chat);
        void DeleteChat(int id);
    }
}
