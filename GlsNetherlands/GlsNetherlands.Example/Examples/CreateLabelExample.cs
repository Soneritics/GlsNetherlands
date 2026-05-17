using GlsNetherlands.Exceptions;
using GlsNetherlands.Models;
using GlsNetherlands.Models.Requests;

namespace GlsNetherlands.Example.Examples;

public class CreateLabelExample(GlsNetherlandsApi api) : IExample
{
    public async Task RunAsync()
    {
        Console.WriteLine("Creating label...");

        var request = new CreateLabelRequest
        {
            Shiptype = ShipType.P,
            LabelType = LabelResultType.Pdf,
            ReturnRoutingData = true,
            TrackingLinkType = TrackingLinkType.Shipment,
            Addresses = new DeliveryAddresses
            {
                DeliveryAddress = new DeliveryAddress
                {
                    Name1 = "Jan de Tester",
                    Street = "Pieterpad",
                    HouseNo = "1",
                    HouseNoExt = "b",
                    ZipCode = "6932NC",
                    City = "Arnhem",
                    CountryCode = "NL",
                    Contact = "Jan de Tester",
                    Phone = "0612345678",
                    Email = "jan@de-tester.nl",
                    AddresseeType = AddresseeType.Private
                }
            },
            Units =
            [
                new Unit
                {
                    UnitId = "1234566789"
                }
            ],
            Services = new GlsNetherlands.Models.Services
            {
                SaturdayService = true
            }
        };

        try
        {
            var apiResult = await api.LabelService.CreateLabelAsync(request);

            if (apiResult.Error)
            {
                Console.WriteLine($"Label creation failed with message: {apiResult.Errors?.Keys.FirstOrDefault()} - {apiResult.Errors?.Values.FirstOrDefault()}");
            }
            else
            {
                var unit = apiResult.Units!.FirstOrDefault();

                Console.WriteLine($"Label created. Tracking link: {apiResult.ShipmentTrackingLink}");
                Console.WriteLine($"Unit no: {unit!.UnitNo}");
                Console.WriteLine($"Unique no: {unit.UniqueNo}");
            }
        }
        catch (CustomerNumberUnknownException ex)
        {
            Console.WriteLine($"CustomerNumberUnknownException: {ex.Message}");
        }
    }
}
