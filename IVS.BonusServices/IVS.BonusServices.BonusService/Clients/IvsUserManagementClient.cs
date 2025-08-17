using AutoMapper;
using IVS.UserManagementService.Client;

namespace IVS.BonusServices.BonusService.Clients;

public interface IIvsUserManagementClient
{
    Task<IvsUserRoleInfoResult> GetUserRoleInfoAsync(long userRoleId, CancellationToken token);
}

public class IvsUserManagementClient : IIvsUserManagementClient
{
    private readonly IMapper _mapper;
    private readonly IUserManagementClient _userManagementClient;

    public IvsUserManagementClient(HttpClient httpClient, IMapper mapper)
    {
        _mapper = mapper;
        _userManagementClient = UserManagementClient.Create(httpClient);
    }

    public async Task<IvsUserRoleInfoResult> GetUserRoleInfoAsync(long userRoleId, CancellationToken token)
    {
        IUserManagementResponse<UserRoleInfo?> response = await _userManagementClient.GetUserRoleInfoAsync((int) userRoleId, token);
        if (response == null)
        {
            return new IvsUserRoleInfoResult()
            {
                IsSuccess = false,
                ErrorMessage = $"userRoleId not exist {userRoleId}"
            };
        }
        return _mapper.Map<IvsUserRoleInfoResult>(response);
    }
}