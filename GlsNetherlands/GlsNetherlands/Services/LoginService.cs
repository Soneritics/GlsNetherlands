using GlsNetherlands.Models;
using GlsNetherlands.Models.Requests;
using GlsNetherlands.Models.Responses;
using GlsNetherlands.Services.Interfaces;

namespace GlsNetherlands.Services;

public class LoginService(string username, string password, HttpClient httpClient)
    : ServiceBase(username, password, httpClient),
        ILoginService
{
    public Task<ApiValidateLoginResponseObject> ValidateLoginAsync() =>
        GetApiResult<ApiValidateLoginResponseObject>(
            HttpMethod.Post,
            "Authentication/ValidateLogin?api-version=1.0",
            new ValidateLoginRequest
            {
                Username = Username,
                Password = Password
            });
}