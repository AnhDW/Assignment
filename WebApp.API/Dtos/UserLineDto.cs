using WebApp.API.Dtos_HiPro;
using WebApp.API.Entities;
using WebApp.API.Entities_HiPro;

namespace WebApp.API.Dtos
{
    public class UserLineDto
    {
        public int Id { get; set; }
        public string UserCode { get; set; }
        public int? LineCode { get; set; }

        public UserDto? User { get; set; }
        public DmChuyenDto? DmChuyen { get; set; }
    }
}
