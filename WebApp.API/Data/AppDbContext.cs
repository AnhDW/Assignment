using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;
using WebApp.API.Entities;

namespace WebApp.API.Data
{
    public class AppDbContext : IdentityDbContext<ApplicationUser>
    {
        public DbSet<ApplicationUser> ApplicationUsers { get; set; }
        public DbSet<Assignment> Assignments1 { get; set; }
        public DbSet<Chat> Chats { get; set; }
        public DbSet<Log> Logs { get; set; }
        public DbSet<LineDiagram> LineDiagrams { get; set; }
        public DbSet<Feedback> Feedbacks { get; set; }
        public DbSet<FeedbackResponse> FeedbackResponses { get; set; }
        public DbSet<UserLine> UserLines { get; set; }
        public DbSet<EmployeeScan> EmployeeScans { get; set; }
        public DbSet<IpLine> IpLines { get; set; }
        public DbSet<AdditionalOutput> AdditionalOutputs { get; set; }
        public DbSet<LineDiagramSchedule> LineDiagramSchedules { get; set; }
        public DbSet<Job> Jobs { get; set; }
        public DbSet<Lock> Locks { get; set; }

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            
            builder.Entity<ApplicationUser>()
                .HasIndex(u => u.Code)
                .HasDatabaseName("idx_user_code");
            
            builder.Entity<ApplicationUser>()
                .HasIndex(u => u.FullName)
                .HasDatabaseName("idx_user_fullname");
            
            builder.Entity<Chat>()
                .HasOne(s => s.Sender)
                .WithMany(s => s.SenderList)
                .HasForeignKey(c => c.SenderId)
                .OnDelete(DeleteBehavior.Restrict);
            
            builder.Entity<Chat>()
                .HasOne(s => s.Receiver)
                .WithMany(s => s.RecipientList)
                .HasForeignKey(c => c.ReceiverId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<ApplicationUser>()
                .HasMany(x => x.Assignments1)
                .WithOne(x => x.User)
                .HasForeignKey(x => x.SoThe)
                .HasPrincipalKey(x => x.Code);
            
            builder.Entity<ApplicationUser>()
                .HasMany(x => x.UserLines)
                .WithOne(x => x.User)
                .HasForeignKey(x => x.UserCode)
                .HasPrincipalKey(x => x.Code);

            builder.Entity<ApplicationUser>()
                .HasMany(x => x.EmployeeScans)
                .WithOne(x => x.User)
                .HasForeignKey(x => x.UserCode)
                .HasPrincipalKey(x => x.Code);

            builder.Entity<ApplicationUser>()
                .HasMany(x=>x.Logs)
                .WithOne(x=>x.User)
                .HasForeignKey(x=>x.UserId);

            builder.Entity<ApplicationUser>()
                .HasMany(x => x.Feedbacks)
                .WithOne(x => x.User)
                .HasForeignKey(x => x.UserId);

            builder.Entity<ApplicationUser>()
                .HasMany(x => x.FeedbackResponses) 
                .WithOne(x => x.User)
                .HasForeignKey(x=>x.UserId);

            builder.Entity<ApplicationUser>()
                .HasOne(x => x.Job)
                .WithMany(x => x.Users)
                .HasForeignKey(x=>x.JobId);

            builder.Entity<Lock>()
                .HasOne(x=>x.User)
                .WithMany(x=>x.Locks)
                .HasForeignKey(x=>x.UserId);

            builder.Entity<Feedback>()
                .HasMany(x => x.FeedbackReponses)
                .WithOne(x => x.Feedback)
                .HasForeignKey(x => x.FeedbackId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<FeedbackResponse>()
                .HasMany(x => x.FeedbackResponses)
                .WithOne(x => x.ParentResponse)
                .HasForeignKey(x => x.ParentResponseId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<AdditionalOutput>()
                .HasKey(x => new { x.ProductCode, x.LineCode, x.Date });

            builder.Entity<IpLine>()
                .HasKey(x => x.LineCode);
        }

    }
}
