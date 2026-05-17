using GlsNetherlands.Models;
using GlsNetherlands.Models.Requests;
using GlsNetherlands.Models.Responses;
using GlsNetherlands.Services.Interfaces;

namespace GlsNetherlands.Services;

public class LabelService(string username, string password, string? customerNo, HttpClient httpClient)
    : ServiceBase(username, password, httpClient),
        ILabelService
{
    private string? CustomerNo { get; } = customerNo;

    public Task<ApiCreateLabelResponseObject> CreateLabelAsync(CreateLabelRequest request)
    {
        request.Username = Username;
        request.Password = Password;
        request.CustomerNo ??= CustomerNo;

        return GetApiResult<ApiCreateLabelResponseObject>(
            HttpMethod.Post,
            "Label/Create?api-version=1.0",
            request);
    }

    public Task<ApiConfirmLabelResponseObject> ConfirmLabelAsync(ConfirmLabelRequest request)
    {
        request.Username = Username;
        request.Password = Password;

        return GetApiResult<ApiConfirmLabelResponseObject>(
            HttpMethod.Post,
            "Label/Confirm?api-version=1.0",
            request);
    }
}
