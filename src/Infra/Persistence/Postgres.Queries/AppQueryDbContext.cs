namespace Suspect.TaskPro.Infra.Persistence.Postgres.Queries;

using Microsoft.EntityFrameworkCore;
using OysterFx.Infra.Auth.UserServices;
using OysterFx.Infra.Persistence.RDB.Queries;
using Suspect.TaskPro.Infra.Persistence.Postgres.Queries.PersonalAgenda.DailyPlans.Entities;
using Suspect.TaskPro.Infra.Persistence.Postgres.Queries.PersonalAgenda.PersonalNotes.Entities;
using Suspect.TaskPro.Infra.Persistence.Postgres.Queries.Scoring.DailyScores.Entities;
using Suspect.TaskPro.Infra.Persistence.Postgres.Queries.Scoring.UserRewards.Entities;
using Suspect.TaskPro.Infra.Persistence.Postgres.Queries.Tasks.Entities;

public class AppQueryDbContext : QueryDbContext
{
    private readonly IUserInfoService _userInfoService;

    public DbSet<DailyPlan> DailyPlans { get; set; }
    public DbSet<DailyPlanItem> DailyPlanItem { get; set; }
    public DbSet<PersonalNote> PersonalNotes { get; set; }
    public DbSet<DailyScore> DailyScores { get; set; }
    public DbSet<UserScoreTransaction> UserScoreTransactions { get; set; }
    public DbSet<UserRewardNotification> UserRewardNotifications { get; set; }
    public DbSet<WorkItem> WorkItems { get; set; }
    public DbSet<WorkItemSchedule> WorkItemSchedule { get; set; }
    public AppQueryDbContext(DbContextOptions<AppQueryDbContext> options, IUserInfoService userInfoService) : base(options)
    {
        _userInfoService = userInfoService;
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
      
        modelBuilder.Entity<DailyPlan>().HasQueryFilter(x => x.CreatedByUserId == _userInfoService.UserId);

        modelBuilder.Entity<PersonalNote>().HasQueryFilter(x => x.CreatedByUserId == _userInfoService.UserId);

        
        modelBuilder.Entity<DailyScore>().HasQueryFilter(x => x.UserId == _userInfoService.UserId);

        modelBuilder.Entity<UserScoreTransaction>().HasQueryFilter(x => x.UserId == _userInfoService.UserId);

         modelBuilder.Entity<UserRewardNotification>().HasQueryFilter(x => x.UserId == _userInfoService.UserId);

        modelBuilder.Entity<WorkItem>().HasQueryFilter(w => w.CreatedByUserId == _userInfoService.UserId);
    }
}


