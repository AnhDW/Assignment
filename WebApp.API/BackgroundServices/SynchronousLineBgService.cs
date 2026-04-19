
using WebApp.API.Entities_HiPro;
using WebApp.API.Service_HiPro;
using WebApp.API.Service_HiPro.IService_HiPro;
using WebApp.API.Service_HiTimeSheet;
using WebApp.API.Service_HiTimeSheet.IService_HiTimeSheet;

namespace WebApp.API.BackgroundServices
{
    public class SynchronousLineBgService : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;

        public SynchronousLineBgService(IServiceScopeFactory scopeFactory)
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
                    var chuyenService = scope.ServiceProvider.GetRequiredService<IDmChuyenService>();

                    var lines = await chuyenService.GetChuyens();
                    int success = 0, fail = 0;
                    var tasks = new List<Task>();
                    foreach (var line in lines)
                    {
                        tasks.Add(Task.Run(async () =>
                        {
                            var phongBanIds = await hrPhongBanService.GetHrPhongBanIdByLineCodeAsync(line.MaChuyen ?? -100);
                            var userCodes = await hrNhanVienLichSuChuyenPhongService.GetUserCodeByDepartmentAndDateAsync(phongBanIds, DateTime.Now.Date);
                            var laoDongs = await dmLaoDongService.GetUsersAsync(userCodes);
                            var laoDongTasks = new List<Task>();
                            foreach (var laoDong in laoDongs)
                            {
                                laoDongTasks.Add(Task.Run(async () =>
                                {
                                    if (await dmLaoDongService.UpdateLineAsync(laoDong.SoThe!, line.Oid))
                                    {
                                        success += 1;
                                    }
                                    else
                                    {
                                        fail += 1;
                                    }
                                }));
                            }
                            await Task.WhenAll(laoDongTasks);
                        }));
                    }
                    await Task.WhenAll(tasks);
                }

                await Task.Delay(TimeSpan.FromHours(1), stoppingToken);
            }

        }
    }
}
