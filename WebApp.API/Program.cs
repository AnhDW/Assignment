using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using WebApp.API.BackgroundServices;
using WebApp.API.Data;
using WebApp.API.Entities;
using WebApp.API.Entities_eGMF;
using WebApp.API.Entities_HiAndon;
using WebApp.API.Entities_HiPro;
using WebApp.API.Entities_HiTimeSheet;
using WebApp.API.Entities_IT_VLH;
using WebApp.API.Extensions;
using WebApp.API.Service_HiPro;
using WebApp.API.Service_HiPro.IService_HiPro;
using WebApp.API.Service_HiTimeSheet;
using WebApp.API.Service_HiTimeSheet.IService_HiTimeSheet;
using WebApp.API.Services;
using WebApp.API.Services.IServices;
using WebApp.API.Services_IT_VLH;
using WebApp.API.Services_IT_VLH.IServices_IT_VLH;
using WebApp.API.SignalR;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

//VLH
builder.Services.AddDbContextFactory<AppDbContext>(options =>
options.UseSqlServer(builder.Configuration.GetConnectionString("AssignmentApiConnection"),
        sqlOptions => sqlOptions.EnableRetryOnFailure(5, TimeSpan.FromSeconds(10), null)), ServiceLifetime.Scoped);
builder.Services.AddDbContextFactory<HiProContext>(options =>
options.UseSqlServer(builder.Configuration.GetConnectionString("HiProConnection"),
        sqlOptions => sqlOptions.EnableRetryOnFailure(5, TimeSpan.FromSeconds(10), null)), ServiceLifetime.Scoped);
builder.Services.AddDbContextFactory<HiAndonContext>(options =>
options.UseSqlServer(builder.Configuration.GetConnectionString("HiAndonConnection"),
        sqlOptions => sqlOptions.EnableRetryOnFailure(5, TimeSpan.FromSeconds(10), null)), ServiceLifetime.Scoped);
builder.Services.AddDbContextFactory<EGmfContext>(options =>
options.UseSqlServer(builder.Configuration.GetConnectionString("eGMFConnection"),
        sqlOptions => sqlOptions.EnableRetryOnFailure(5, TimeSpan.FromSeconds(10), null)), ServiceLifetime.Scoped);
builder.Services.AddDbContextFactory<HiTimeSheetContext>(options =>
options.UseSqlServer(builder.Configuration.GetConnectionString("HiTimeSheetConnection"),
        sqlOptions => sqlOptions.EnableRetryOnFailure(5, TimeSpan.FromSeconds(10), null)), ServiceLifetime.Scoped);
builder.Services.AddDbContextFactory<IT_VLHContext>(options =>
options.UseSqlServer(builder.Configuration.GetConnectionString("ITVLHConnection"),
        sqlOptions => sqlOptions.EnableRetryOnFailure(5, TimeSpan.FromSeconds(10), null)), ServiceLifetime.Scoped);

//CT
//builder.Services.AddDbContextFactory<AppDbContext>(options =>
//options.UseSqlServer(builder.Configuration.GetConnectionString("AssignmentApiCTConnection")), ServiceLifetime.Scoped);
//builder.Services.AddDbContextFactory<HiProContext>(options =>
//options.UseSqlServer(builder.Configuration.GetConnectionString("HiProCTConnection")), ServiceLifetime.Scoped);
//builder.Services.AddDbContext<HiAndonContext>(options =>
//options.UseSqlServer(builder.Configuration.GetConnectionString("HiAndonCTConnection")));
//builder.Services.AddDbContextFactory<EGmfContext>(options =>
//options.UseSqlServer(builder.Configuration.GetConnectionString("eGMFCTConnection")), ServiceLifetime.Scoped);
//builder.Services.AddDbContextFactory<HiTimeSheetContext>(options =>
//options.UseSqlServer(builder.Configuration.GetConnectionString("HiTimeSheetCTConnection")), ServiceLifetime.Scoped);
//builder.Services.AddDbContextFactory<IT_VLHContext>(options =>
//options.UseSqlServer(builder.Configuration.GetConnectionString("ITCTConnection")), ServiceLifetime.Scoped);

builder.Services.AddScoped<DbContextTransactionManager>();

builder.Services.Configure<JwtOptions>(builder.Configuration.GetSection("ApiSettings:JwtOptions"));
builder.Services.AddIdentity<ApplicationUser, IdentityRole>()
    .AddEntityFrameworkStores<AppDbContext>()
    .AddDefaultTokenProviders();
builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", builder =>
    {
        builder
        .AllowAnyOrigin()
        .AllowAnyMethod()
        .AllowAnyHeader();

    });
});

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", builder =>
    {
        builder
            .WithOrigins(
            "http://113.161.232.169:7878",
            "http://113.161.232.169:7979",
            "http://192.168.1.192:7878",
            "http://192.168.1.192:7979", 
            "https://tienichnoibo.vietlonghung.com.vn",
            "http://localhost:3000",
            "http://localhost:3001",
            "https://test.vietlonghung.com.vn",
            "http://192.168.1.61:3000"    
            )
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials();
    });
});


//assignment
builder.Services.AddScoped<ILogService, LogService>();
builder.Services.AddScoped<IJobService, JobService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IFileService, FileService>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IChatService, ChatService>();
builder.Services.AddScoped<ILockService, LockService>();
builder.Services.AddScoped<IIpLineService, IpLineService>();
builder.Services.AddScoped<IFeedbackService, FeedbackService>();
builder.Services.AddScoped<IUserLineService, UserLineService>();
builder.Services.AddScoped<IAssignmentService, AssignmentService>();
builder.Services.AddScoped<IJwtTokenGenerator, JwtTokenGenerator>();
builder.Services.AddScoped<ILineDiagramService, LineDiagramService>();
builder.Services.AddScoped<IEmployeeScanService, EmployeeScanService>();
builder.Services.AddScoped<IFeedbackResponseService, FeedbackResponseService>();
builder.Services.AddScoped<IDatabaseMaintenanceService, DatabaseMaintenanceService>();
builder.Services.AddScoped<ILineDiagramScheduleService, LineDiagramScheduleService>();
//hi pro
builder.Services.AddScoped<IDmChuyenService, DmChuyenService>();
builder.Services.AddScoped<IDmLaoDongService, DmLaoDongService>();
builder.Services.AddScoped<IDmSanPhamService, DmSanPhamService>();
builder.Services.AddScoped<INvSoDoChuyenService, NvSoDoChuyenService>();
builder.Services.AddScoped<IDmCongDoanChuanService, DmCongDoanChuanService>();
builder.Services.AddScoped<INvSoDoChuyenTramService, NvSoDoChuyenTramService>();
builder.Services.AddScoped<IAdditionalOutputService, AdditionalOutputService>();
builder.Services.AddScoped<IBaoCaoNangSuatNgayService, BaoCaoNangSuatNgayService>();
builder.Services.AddScoped<INvSoDoChuyenTramLaoDongService, NvSoDoChuyenTramLaoDongService>();
builder.Services.AddScoped<INvSoDoChuyenTramCongDoanService, NvSoDoChuyenTramCongDoanService>();
builder.Services.AddScoped<INvQuiTrinhCongNgheChiTietService, NvQuiTrinhCongNgheChiTietService>();
builder.Services.AddScoped<INvQuiTrinhCongNgheService, NvQuiTrinhCongNgheService>();

//hi time sheet
builder.Services.AddScoped<IHrPhongBanService, HrPhongBanService>();
builder.Services.AddScoped<IHrNhanVienService, HrNhanVienService>();
builder.Services.AddScoped<IHrLyDoVangService, HrLyDoVangService>();
builder.Services.AddScoped<IHrNhanVienChamCongHangNgayService, HrNhanVienChamCongHangNgayService>();
builder.Services.AddScoped<IHrNhanVienLichSuChuyenPhongService, HrNhanVienLichSuChuyenPhongService>();
builder.Services.AddScoped<IHrNhanVienLichSuChuyenPhongViTriService, HrNhanVienLichSuChuyenPhongViTriService>();

// it vlh
builder.Services.AddScoped<ITheTuService, TheTuService>();

builder.Services.AddSignalR();

builder.AddAppAuthetication();
// background services
builder.Services.AddHostedService<SynchronousBgService>();
builder.Services.AddHostedService<SynchronousLineBgService>();

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("MemberPolicy", policy => policy.RequireRole("Member"));
    options.AddPolicy("LeaderPolicy", policy => policy.RequireRole("Leader"));
    options.AddPolicy("AdminPolicy", policy => policy.RequireRole("Admin"));
});

var app = builder.Build();
using (var scope = app.Services.CreateScope())
{
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    string[] roleNames = { "Member", "Leader", "Admin" };

    foreach (var roleName in roleNames)
    {
        var roleExist = await roleManager.RoleExistsAsync(roleName);
        if (!roleExist)
        {
            await roleManager.CreateAsync(new IdentityRole(roleName));
        }
    }
}
//Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
else
{
app.UsePathBase("/back-end");
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/back-end/swagger/v1/swagger.json", "My API v1");
        options.RoutePrefix = string.Empty;
    });

}


//app.UseCors("AllowAll");
app.UseCors("AllowFrontend");

app.UseHttpsRedirection();

app.MapHub<ChatHub>("chat-hub");

app.UseAuthentication();
app.UseAuthorization();

app.UseStaticFiles();

app.MapControllers(); 
AddlyMigration();
app.Run();

void AddlyMigration()
{
    using (var scope = app.Services.CreateScope())
    {
        var _db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        if (_db.Database.GetPendingMigrations().Count() > 0)
        {
            _db.Database.Migrate();
        }
    }
}