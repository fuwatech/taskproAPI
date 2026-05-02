namespace Supect.TaskPro.Infra.InternalServices.UserApiCaller.ServiceCallers;

using Microsoft.Extensions.Options;
using OysterFx.Infra.Auth.JwtServices;
using Supect.TaskPro.Infra.InternalServices.UserApiCaller.Abstractions;
using Supect.TaskPro.Infra.InternalServices.UserApiCaller.Models.Commands;
using Supect.TaskPro.Infra.InternalServices.UserApiCaller.Models.Constants;
using Supect.TaskPro.Infra.InternalServices.UserApiCaller.Models.Queries.GetUserIdByMobileNumber;
using Supect.TaskPro.Infra.InternalServices.UserApiCaller.Models.Queries.GetUsersByIds;
using Supect.TaskPro.Infra.InternalServices.UserApiCaller.Models.Queries.SearchUsers;
using Supect.TaskPro.Infra.InternalServices.UserApiCaller.Models.Queries.GetUsersBatch;

public class UserService : IUserService
{
    private readonly IOptions<UserServiceOptions> _userOptions;
    private readonly HttpService _httpService;
    private readonly IGenerateDafaultJwtTokenService _generateDafaultJwtTokenService;
    private readonly string _baseURL = string.Empty;

    public UserService(
        IOptions<UserServiceOptions> userOptions,
        HttpService httpService,
        IGenerateDafaultJwtTokenService generateDafaultJwtTokenService)
    {
        _userOptions = userOptions;
        _httpService = httpService;
        _generateDafaultJwtTokenService = generateDafaultJwtTokenService;
        _baseURL = _userOptions.Value.BaseURL;
    }

    public async Task<GetUserIdByMobileNumberResponse> GetUserIdByMobileNumber(
        GetUserIdByMobileNumberReqeust request,
        string baseUrl = "")
    {
        try
        {
            var url = string.IsNullOrEmpty(baseUrl) ? $"{_baseURL}{request.Path}" : $"{baseUrl}{request.Path}";
            var (success, error) = await _httpService.GetAsync<GetUserIdByMobileNumberResponse, List<string>>(url);

            if (error != null && error.Any())
            {
                return new GetUserIdByMobileNumberResponse
                {
                    IsSuccess = false,
                    Message = string.Join(", ", error)
                };
            }

            return success ?? new GetUserIdByMobileNumberResponse { IsSuccess = false };
        }
        catch (Exception ex)
        {
            return new GetUserIdByMobileNumberResponse
            {
                IsSuccess = false,
                Message = $"خطا در ارتباط با سرویس کاربر: {ex.Message}"
            };
        }
    }

    public async Task<GetUsersBatchResponse> GetUsersBatchIDs(GetUsersBatchRequest request, string baseUrl = "")
    {
        var url = string.IsNullOrEmpty(baseUrl) ? $"{_baseURL}api/Auth/getUsers/{request.page}" : $"{baseUrl}api/Auth/getUsers/{request.page}";
        var (success, error) = await _httpService.GetAsync<GetUsersBatchResponse, List<string>>(url);
        if (error != null && error.Any())
        {
            return new GetUsersBatchResponse
            {
                IsSuccess = false,
                Message = string.Join(", ", error)
            };
        }

        return success ?? new GetUsersBatchResponse { IsSuccess = false };
    }

    public async Task<SearchUsersResponse> SearchUsers(SearchUsersRequest request, string baseUrl = "")
    {
        try
        {
            var queryParts = new List<string>();
            if (!string.IsNullOrWhiteSpace(request.UserId))
                queryParts.Add($"userId={Uri.EscapeDataString(request.UserId)}");
            if (!string.IsNullOrWhiteSpace(request.MobileNumber))
                queryParts.Add($"mobileNumber={Uri.EscapeDataString(request.MobileNumber)}");

            queryParts.Add($"page={request.Page}");
            queryParts.Add($"pageSize={request.PageSize}");

            var endpoint = $"api/Auth/users/search?{string.Join("&", queryParts)}";
            var url = string.IsNullOrEmpty(baseUrl) ? $"{_baseURL}{endpoint}" : $"{baseUrl}{endpoint}";
            var (success, error) = await _httpService.GetAsync<SearchUsersResponse, List<string>>(url);

            if (error != null && error.Any())
            {
                return new SearchUsersResponse
                {
                    IsSuccess = false,
                    Message = string.Join(", ", error)
                };
            }

            return success ?? new SearchUsersResponse { IsSuccess = false };
        }
        catch (Exception ex)
        {
            return new SearchUsersResponse
            {
                IsSuccess = false,
                Message = $"خطا در ارتباط با سرویس کاربر: {ex.Message}"
            };
        }
    }

    public async Task<GetUsersByIdsResponse> GetUsersByIds(GetUsersByIdsRequest request, string baseUrl = "")
    {
        try
        {
            var url = string.IsNullOrEmpty(baseUrl)
                ? $"{_baseURL}api/Auth/users/by-ids"
                : $"{baseUrl}api/Auth/users/by-ids";

            var (success, error) = await _httpService.PostAsync<GetUsersByIdsRequest, GetUsersByIdsResponse, List<string>>(url, request);

            if (error != null && error.Any())
            {
                return new GetUsersByIdsResponse
                {
                    IsSuccess = false,
                    Message = string.Join(", ", error)
                };
            }

            return success ?? new GetUsersByIdsResponse { IsSuccess = false };
        }
        catch (Exception ex)
        {
            return new GetUsersByIdsResponse
            {
                IsSuccess = false,
                Message = $"خطا در ارتباط با سرویس کاربر: {ex.Message}"
            };
        }
    }

    public async Task<RegisterUserResponse> Register(RegisterUserRequest request, string baseUrl = "")
    {
        try
        {
            var url = string.IsNullOrEmpty(baseUrl) ? $"{_baseURL}api/Auth/register" : $"{baseUrl}api/Auth/register";
            var (success, error) = await _httpService.PostAsync<RegisterUserRequest, RegisterUserResponse, List<string>>(url, request);

            if (error != null && error.Any())
            {
                return new RegisterUserResponse
                {
                    IsSuccess = false,
                    Message = string.Join(", ", error),
                    UserId = string.Empty
                };
            }

            return success ?? new RegisterUserResponse
            {
                IsSuccess = false,
                Message = "پاسخی از سرویس دریافت نشد"
            };
        }
        catch (Exception ex)
        {
            return new RegisterUserResponse
            {
                IsSuccess = false,
                Message = $"خطا در ارتباط با سرویس کاربر: {ex.Message}",
                UserId = string.Empty
            };
        }
    }

    public async Task<GetUserByIdResponse> GetUserById(GetUserByIdRequest request, string baseUrl = "")
    {
        try
        {
            var url = string.IsNullOrEmpty(baseUrl)
                ? $"{_baseURL}api/Auth/user/{request.UserId}"
                : $"{baseUrl}api/Auth/user/{request.UserId}";

            var (success, error) = await _httpService.GetAsync<GetUserByIdResponse, List<string>>(url);

            if (error != null && error.Any())
            {
                return new GetUserByIdResponse
                {
                    IsSuccess = false,
                    Message = string.Join(", ", error)
                };
            }

            return success ?? new GetUserByIdResponse { IsSuccess = false };
        }
        catch (Exception ex)
        {
            return new GetUserByIdResponse
            {
                IsSuccess = false,
                Message = $"خطا در ارتباط با سرویس کاربر: {ex.Message}"
            };
        }
    }

    public async Task<UpdateUserProfileResponse> UpdateUserProfile(UpdateUserProfileRequest request, string baseUrl = "")
    {
        try
        {
            if (string.IsNullOrWhiteSpace(request.UserId))
            {
                return new UpdateUserProfileResponse
                {
                    IsSuccess = false,
                    Message = "User id is required."
                };
            }

            var url = string.IsNullOrEmpty(baseUrl)
                ? $"{_baseURL}api/Auth/user/{request.UserId}/profile"
                : $"{baseUrl}api/Auth/user/{request.UserId}/profile";

            var payload = new
            {
                request.DisplayName,
                request.ProfileImageUrl
            };

            var (success, error) = await _httpService.PostAsync<object, UpdateUserProfileResponse, List<string>>(url, payload);

            if (error != null && error.Any())
            {
                return new UpdateUserProfileResponse
                {
                    UserId = request.UserId,
                    IsSuccess = false,
                    Message = string.Join(", ", error)
                };
            }

            return success ?? new UpdateUserProfileResponse
            {
                UserId = request.UserId,
                IsSuccess = false
            };
        }
        catch (Exception ex)
        {
            return new UpdateUserProfileResponse
            {
                UserId = request.UserId,
                IsSuccess = false,
                Message = $"خطا در ارتباط با سرویس کاربر: {ex.Message}"
            };
        }
    }

    private string GetJwtToken() => _generateDafaultJwtTokenService.ExecuteAsync().Result;
}
