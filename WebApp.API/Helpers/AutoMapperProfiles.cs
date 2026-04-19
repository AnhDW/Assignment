using AutoMapper;
using WebApp.API.Dtos;
using WebApp.API.Dtos_HiPro;
using WebApp.API.Dtos_HiTimeSheet;
using WebApp.API.Entities;
using WebApp.API.Entities_HiPro;
using WebApp.API.Entities_HiTimeSheet;

namespace WebApp.API.Helpers
{
    public class AutoMapperProfiles : Profile
    {
        public AutoMapperProfiles()
        {
            //assignment
            CreateMap<Log, LogDto>().ReverseMap();
            CreateMap<EmployeeScan, EmployeeScanDto>().ReverseMap();
            CreateMap<Chat, ChatDto>().ReverseMap();
            CreateMap<ApplicationUser, UserDto>().ReverseMap();
            CreateMap<Assignment, AssignmentDto>().ReverseMap();
            CreateMap<UpdateAssignmentDto, Assignment>()
                .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));
            CreateMap<LineDiagram, LineDiagramDto>().ReverseMap();
            CreateMap<Feedback, FeedbackDto>().ReverseMap();
            CreateMap<FeedbackResponse, FeedbackResponseDto>().ReverseMap();
            CreateMap<UserLine, UserLineDto>().ReverseMap();
            CreateMap<IpLine, IpLineDto>().ReverseMap();
            CreateMap<AdditionalOutput, AdditionalOutputDto>().ReverseMap();
            CreateMap<LineDiagramSchedule, LineDiagramScheduleDto>().ReverseMap();
            CreateMap<Job, JobDto>().ReverseMap();
            //hi pro
            CreateMap<DmLaoDong, DmLaoDongDto>().ReverseMap();
            CreateMap<DmSanPham, DmSanPhamDto>().ReverseMap();
            CreateMap<DmChuyen, DmChuyenDto>().ReverseMap();
            CreateMap<DmCongDoanChuan, DmCongDoanChuanDto>().ReverseMap();

            CreateMap<NvQuiTrinhCongNghe, NvQuiTrinhCongNgheDto>().ReverseMap();
            CreateMap<NvSoDoChuyen, NvSoDoChuyenDto>().ReverseMap();
            CreateMap<NvSoDoChuyenTram, NvSoDoChuyenTramDto>().ReverseMap();
            CreateMap<NvSoDoChuyenTramCongDoan, NvSoDoChuyenTramCongDoanDto>().ReverseMap();
            CreateMap<NvSoDoChuyenTramLaoDong, NvSoDoChuyenTramLaoDongDto>().ReverseMap();

            //hi time sheet
            CreateMap<HrLyDoVang, HrLyDoVangDto>().ReverseMap();


        }
    }
}
