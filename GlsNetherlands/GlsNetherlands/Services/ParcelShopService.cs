using GlsNetherlands.Models.Requests;
using GlsNetherlands.Models.Responses;
using GlsNetherlands.Services.Interfaces;

namespace GlsNetherlands.Services;

public class ParcelShopService(string username, string password, HttpClient httpClient)
    : ServiceBase(username, password, httpClient),
        IParcelShopService
{
    public Task<ApiGetParcelShopsResponseObject> GetListAsync(GetParcelShopsRequest request)
    {
        request.Username = Username;
        request.Password = Password;

        return GetApiResult<ApiGetParcelShopsResponseObject>(
            HttpMethod.Post,
            "ParcelShop/GetParcelShops?api-version=1.0",
            request);
    }
}
