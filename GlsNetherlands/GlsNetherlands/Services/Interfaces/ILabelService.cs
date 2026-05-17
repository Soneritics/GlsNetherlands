using GlsNetherlands.Models;
using GlsNetherlands.Models.Requests;
using GlsNetherlands.Models.Responses;

namespace GlsNetherlands.Services.Interfaces;

public interface ILabelService
{
    Task<ApiCreateLabelResponseObject> CreateLabelAsync(CreateLabelRequest request);

    Task<ApiConfirmLabelResponseObject> ConfirmLabelAsync(ConfirmLabelRequest request);
}
