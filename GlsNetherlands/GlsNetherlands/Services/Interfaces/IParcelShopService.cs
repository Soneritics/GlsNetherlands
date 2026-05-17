using GlsNetherlands.Models.Requests;
using GlsNetherlands.Models.Responses;

namespace GlsNetherlands.Services.Interfaces;

public interface IParcelShopService
{
    Task<ApiGetParcelShopsResponseObject> GetListAsync(GetParcelShopsRequest request);
}
