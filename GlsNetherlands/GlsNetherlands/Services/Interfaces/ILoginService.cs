using GlsNetherlands.Models;
using GlsNetherlands.Models.Responses;

namespace GlsNetherlands.Services.Interfaces;

public interface ILoginService
{
    Task<ApiValidateLoginResponseObject> ValidateLoginAsync();
}