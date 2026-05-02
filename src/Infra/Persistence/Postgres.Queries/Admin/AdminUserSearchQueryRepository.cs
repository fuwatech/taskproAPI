namespace Suspect.TaskPro.Infra.Persistence.Postgres.Queries.Admin;

using OysterFx.Infra.Persistence.RDB.Queries;
using Supect.TaskPro.Infra.InternalServices.UserApiCaller.Abstractions;
using Supect.TaskPro.Infra.InternalServices.UserApiCaller.Models.Queries.SearchUsers;
using Suspect.TaskPro.AppCore.Shared.AdminContracts.Users.Queries;
using Suspect.TaskPro.AppCore.Shared.AdminContracts.Users.Queries.SearchAdminUsers;
using Suspect.TaskPro.Infra.Persistence.Postgres.Queries;

public class AdminUserSearchQueryRepository : QueryRepository<AppQueryDbContext>, IAdminUserSearchQueryRepository
{
    private readonly IUserService _userService;

    public AdminUserSearchQueryRepository(AppQueryDbContext dbContext, IUserService userService) : base(dbContext)
    {
        _userService = userService;
    }

    public async Task<List<SearchAdminUsersQueryResult?>> QueryAsync(SearchAdminUsersQuery query)
    {
        var response = await _userService.SearchUsers(new SearchUsersRequest
        {
            UserId = query.UserId,
            MobileNumber = query.MobileNumber,
            Page = query.Page,
            PageSize = query.PageSize
        });

        if (!response.IsSuccess)
            return [];

        return response.Users
            .Select(x => (SearchAdminUsersQueryResult?)new SearchAdminUsersQueryResult
            {
                UserId = x.UserId,
                MobileNumber = x.MobileNumber
            })
            .ToList();
    }
}
