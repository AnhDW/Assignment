using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using WebApp.API.Data;
using WebApp.API.Dtos;
using WebApp.API.Entities;
using WebApp.API.Helpers;
using WebApp.API.Services.IServices;

namespace WebApp.API.Services
{
    public class ChatService : IChatService
    {
        private readonly AppDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly IMapper _mapper;

        public ChatService(AppDbContext context, IMapper mapper, UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            _context = context;
            _mapper = mapper;
            _userManager = userManager;
            _roleManager = roleManager;
        }

        public void AddChat(Chat chat)
        {
            _context.Chats.Add(chat);
        }

        public void DeleteChat(int id)
        {
            _context.Chats.Remove(_context.Chats.Find(id)!);
        }

        public async Task<ChatDto> GetChat(int id)
        {
            return _mapper.Map<ChatDto>(await _context.Chats.FindAsync(id));
        }

        public async Task<Chat> GetChatById(int id)
        {
            return (await _context.Chats.FindAsync(id))!;
        }

        public async Task<PagedList<ChatDto>> GetChats(ChatParams chatParams)
        {
            var chats = _context.Chats.AsQueryable();

            chats = chatParams.Container switch
            {
                "Inbox" => chats.Where(u => u.ReceiverId == chatParams.UserId && !u.RecipientDeleted),
                "Outbox" => chats.Where(u=>u.SenderId == chatParams.UserId && !u.SenderDeleted),
                _ => chats.Where(u => u.ReceiverId == chatParams.UserId && !u.RecipientDeleted && u.DateRead == null)
            };

            return await PagedList<ChatDto>.CreateAsync(
                chats.AsNoTracking().ProjectTo<ChatDto>(_mapper.ConfigurationProvider),
                chatParams.PageNumber,
                chatParams.PageSize
                );
        }

        public async Task<IEnumerable<ChatDto>> GetChatsThread(string currentUserId, string recipientUserId)
        {
            var chats = await _context.Chats
                .Include(u => u.Sender)
                .Include(u => u.Receiver)
                .Where(
                    m => m.ReceiverId == currentUserId && !m.RecipientDeleted &&
                    m.SenderId == recipientUserId ||
                    m.ReceiverId == recipientUserId && !m.SenderDeleted &&
                    m.SenderId == currentUserId
                ).OrderBy(m => m.CreatedDate).ToListAsync();

            var unreadMessages = chats.Where(m => m.DateRead == null && m.ReceiverId == currentUserId)
                .ToList();

            if (unreadMessages.Any())
            {
                foreach (var message in unreadMessages)
                {
                    message.DateRead = DateTime.UtcNow;
                }

                await _context.SaveChangesAsync();
            }

            return _mapper.Map<IEnumerable<ChatDto>>(chats);
        }

        public void Update(Chat chat)
        {
            _context.Chats.Update(chat);
        }
    }
}
