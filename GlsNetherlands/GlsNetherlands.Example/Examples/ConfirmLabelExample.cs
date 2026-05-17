using GlsNetherlands.Exceptions;
using GlsNetherlands.Models;
using GlsNetherlands.Models.Requests;

namespace GlsNetherlands.Example.Examples;

public class ConfirmLabelExample(GlsNetherlandsApi api) : IExample
{
    public async Task RunAsync()
    {
        Console.Write("Enter the unitNo to confirm: ");
        var unitNo = Console.ReadLine() ?? string.Empty;

        var request = new ConfirmLabelRequest
        {
            Shiptype = ShipType.P,
            UnitNo = unitNo,
            ShippingDate = DateTime.UtcNow
        };

        try
        {
            var apiResult = await api.LabelService.ConfirmLabelAsync(request);

            Console.WriteLine(
                apiResult.Error
                    ? $"Label confirmation failed: {apiResult.Errors?.Keys.FirstOrDefault()} - {apiResult.Errors?.Values.FirstOrDefault()}"
                    : $"Label confirmed. Transaction id: {apiResult.TransactionId}");
        }
        catch (CustomerNumberUnknownException ex)
        {
            Console.WriteLine($"CustomerNumberUnknownException: {ex.Message}");
        }
    }
}
