namespace Supect.TaskPro.Infra.InternalServices.UserApiCaller.Abstractions;

using Supect.TaskPro.Infra.InternalServices.UserApiCaller.Models.Commands;
using Supect.TaskPro.Infra.InternalServices.UserApiCaller.Models.Queries.GetUserIdByMobileNumber;
using Supect.TaskPro.Infra.InternalServices.UserApiCaller.Models.Queries.GetUsersByIds;
using Supect.TaskPro.Infra.InternalServices.UserApiCaller.Models.Queries.SearchUsers;
using Supect.TaskPro.Infra.InternalServices.UserApiCaller.Models.Queries.GetUsersBatch;

public interface IUserService
{
    Task<RegisterUserResponse> Register(RegisterUserRequest request, string baseUrl = "");
    Task<GetUserIdByMobileNumberResponse> GetUserIdByMobileNumber(GetUserIdByMobileNumberReqeust request, string baseUrl = "");
    Task<GetUserByIdResponse> GetUserById(GetUserByIdRequest request, string baseUrl = "");
    Task<UpdateUserProfileResponse> UpdateUserProfile(UpdateUserProfileRequest request, string baseUrl = "");
    Task<GetUsersBatchResponse> GetUsersBatchIDs(GetUsersBatchRequest request, string baseUrl = "");
    Task<GetUsersByIdsResponse> GetUsersByIds(GetUsersByIdsRequest request, string baseUrl = "");
    Task<SearchUsersResponse> SearchUsers(SearchUsersRequest request, string baseUrl = "");
}
