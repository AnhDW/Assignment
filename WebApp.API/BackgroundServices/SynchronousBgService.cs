
using WebApp.API.Entities_HiPro;
using WebApp.API.Service_HiPro.IService_HiPro;
using WebApp.API.Service_HiTimeSheet.IService_HiTimeSheet;

namespace WebApp.API.BackgroundServices
{
    public class SynchronousBgService : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;

        public SynchronousBgService(IServiceScopeFactory scopeFactory)
        {
            _scopeFactory = scopeFactory;
        }
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                using (var scope = _scopeFactory.CreateScope())
                {
                    var hrPhongBanService = scope.ServiceProvider.GetRequiredService<IHrPhongBanService>();
                    var hrNhanVienLichSuChuyenPhongService = scope.ServiceProvider.GetRequiredService<IHrNhanVienLichSuChuyenPhongService>();
                    var dmLaoDongService = scope.ServiceProvider.GetRequiredService<IDmLaoDongService>();
                    var hrNhanVienService = scope.ServiceProvider.GetRequiredService<IHrNhanVienService>();

                    var phongBan = await hrPhongBanService.GetHrPhongBans();
                    //var phongBanIds = phongBan.Where(x => int.Parse(x.MaChuyen ?? "0") > 0).Select(x => x.Id).ToList();
                    var phongBanIds = phongBan
                        .Where(x => !string.IsNullOrEmpty(x.MaChuyen) && int.TryParse(x.MaChuyen, out var maChuyen) && maChuyen > 0)
                        .Select(x => x.Id)
                        .ToList();

                    var userCodesHts = await hrNhanVienLichSuChuyenPhongService.GetUserCodeByDepartmentIdsAndDateAsync(phongBanIds, DateTime.Now.Date);
                    var dmLd = await dmLaoDongService.GetUsersAsync();
                    var userCodesHl = dmLd.Select(x => x.SoThe).ToList();

                    var addUserCodes = userCodesHts.Except(userCodesHl).ToList();
                    var delUserCodes = userCodesHl.Except(userCodesHts).ToList();
                    var hrNhanViensTask = hrNhanVienService.GetByUserCodes(addUserCodes);// nhân viên mới
                    var dmLaoDongsTask = dmLaoDongService.GetUsersAsync(delUserCodes);// nhân viên đã nghỉ việc
                    var dmLaoDongConDiLamTask = dmLaoDongService.GetUsersAsync(userCodesHts); //nhân viên còn làm việc
                    await Task.WhenAll(hrNhanViensTask, dmLaoDongsTask, dmLaoDongConDiLamTask);

                    var hrNhanViens = hrNhanViensTask.Result;
                    var dmLaoDongs = dmLaoDongsTask.Result;
                    var dmLaoDongConDiLam = dmLaoDongConDiLamTask.Result.Where(x=>x.DaNghi == true).ToList();
                    //thêm nhân viên mới vào bảng DmLaoDong
                    foreach (var item in hrNhanViens)
                    {
                        dmLaoDongService.AddUser(new DmLaoDong
                        {
                            Oid = Guid.NewGuid(),
                            SoThe = item.SoThe,
                            HoTen = item.HoTen,
                            ChucVu = Guid.Parse("6B47F9B2-466E-49CF-AC3D-55C06E574AB4"),
                            DaNghi = false,
                            NghiThaiSan = false,
                            DaChuyenBp = false,
                        });
                    }
                    //cập nhật danh sách nhân viên đã nghỉ việc
                    foreach (var item in dmLaoDongs)
                    {
                        item.DaNghi = true;
                        dmLaoDongService.UpdateUser(item);
                    }

                    //cập nhật danh sách nhân viên còn làm việc
                    foreach (var item in dmLaoDongConDiLam)
                    {
                        item.DaNghi = false;
                        dmLaoDongService.UpdateUser(item);
                    }

                    await dmLaoDongService.SaveAllChange();
                }

                await Task.Delay(TimeSpan.FromHours(1), stoppingToken);

            }
        }
    }
}
