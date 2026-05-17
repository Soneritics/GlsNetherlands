using GlsNetherlands.Models;
using GlsNetherlands.Models.Requests;

namespace GlsNetherlands.Example.Examples;

public class GetParcelShopsExample(GlsNetherlandsApi api) : IExample
{
    public async Task RunAsync()
    {
        Console.Write("Enter the zip code: ");
        var zipCode = Console.ReadLine() ?? string.Empty;

        Console.Write("Enter the house nr: ");
        var houseNr = Console.ReadLine() ?? string.Empty;

        Console.WriteLine("Fetching parcel shops...");

        var request = new GetParcelShopsRequest
        {
            CountryCode = "NL",
            ZipCode = zipCode,
            HouseNo = houseNr,
            ShippingDate = DateTime.UtcNow,
            LangCode = LangCode.Nl,
            GlsPointType = GlsPointsRequestType.All
        };

        var apiResult = await api.ParcelShopService.GetListAsync(request);

        if (apiResult.Error)
        {
            Console.WriteLine($"GetParcelShops failed: {apiResult.Errors?.Keys.FirstOrDefault()} - {apiResult.Errors?.Values.FirstOrDefault()}");
            return;
        }

        Console.WriteLine($"Found {apiResult.ParcelShops?.Count ?? 0} parcel shop(s):");
        foreach (var shop in apiResult.ParcelShops ?? [])
        {
            Console.WriteLine($"- [{shop.Type}] {shop.ParcelShopId} {shop.Name} - {shop.Street} {shop.HouseNo}, {shop.Zipcode} {shop.City} ({shop.DistanceMeters}m)");
        }
    }
}
