using GlsNetherlands.Models;

namespace GlsNetherlands.Services.Interfaces;

public interface ILoginService
{
    Task<ApiValidateLoginResponseObject> ValidateLoginAsync();
}