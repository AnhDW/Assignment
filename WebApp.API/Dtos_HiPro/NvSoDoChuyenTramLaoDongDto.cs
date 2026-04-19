using WebApp.API.Entities_HiPro;

namespace WebApp.API.Dtos_HiPro
{
    public class NvSoDoChuyenTramLaoDongDto
    {
        public Guid Oid { get; set; }
        public Guid? LaoDong { get; set; }
        public virtual DmLaoDongDto? LaoDongNavigation { get; set; }
        public virtual NvSoDoChuyenTramDto? TramNavigation { get; set; }

    }
}
