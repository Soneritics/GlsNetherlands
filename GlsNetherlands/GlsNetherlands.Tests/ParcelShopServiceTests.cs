using System.Net;
using GlsNetherlands.Models;
using GlsNetherlands.Models.Requests;
using GlsNetherlands.Tests.TestHelpers;

namespace GlsNetherlands.Tests;

[TestFixture]
public class ParcelShopServiceTests
{
    private static GlsNetherlandsApi CreateApi(TestHttpMessageHandler handler)
    {
        var http = new HttpClient(handler) { BaseAddress = new Uri("https://example.test/") };
        return new GlsNetherlandsApi("user", "pass", test: true, http);
    }

    [Test]
    public async Task GetListAsync_PostsToCorrectEndpoint_AndInjectsCredentials()
    {
        var handler = new TestHttpMessageHandler(HttpStatusCode.OK, """{"error":false,"parcelShops":[]}""");
        var api = CreateApi(handler);

        await api.ParcelShopService.GetListAsync(new GetParcelShopsRequest
        {
            CountryCode = "NL",
            ZipCode = "3543AG",
            LangCode = LangCode.Nl,
            GlsPointType = GlsPointsRequestType.All
        });

        Assert.Multiple(() =>
        {
            Assert.That(handler.LastRequest!.Method, Is.EqualTo(HttpMethod.Post));
            Assert.That(handler.LastRequest!.RequestUri!.ToString(), Does.Contain("ParcelShop/GetParcelShops"));
            Assert.That(handler.LastRequestBody, Does.Contain("\"username\":\"user\""));
            Assert.That(handler.LastRequestBody, Does.Contain("\"password\":\"pass\""));
            Assert.That(handler.LastRequestBody, Does.Contain("\"zipCode\":\"3543AG\""));
            Assert.That(handler.LastRequestBody, Does.Contain("\"langCode\":\"nl\""));
            Assert.That(handler.LastRequestBody, Does.Contain("\"glsPointType\":\"all\""));
            Assert.That(handler.LastRequestBody, Does.Contain("\"amountOfShops\":10"));
        });
    }

    [Test]
    public void GetParcelShopsRequest_DefaultsAmountOfShopsTo10()
    {
        var request = new GetParcelShopsRequest();
        Assert.That(request.AmountOfShops, Is.EqualTo(10));
    }

    [Test]
    public async Task GetListAsync_DeserializesPascalCaseGlsPointType()
    {
        const string response = """
        {
            "error": false,
            "parcelShops": [
                {
                    "type": "ParcelShop",
                    "parcelShopId": "GLS_NL-1",
                    "name": "Shop A",
                    "zipcode": "3543AG",
                    "geoCoordinates": { "lat": 52.11, "lng": 5.04 }
                },
                {
                    "type": "ParcelLocker",
                    "parcelShopId": "GLS_NL-2",
                    "name": "Locker B"
                }
            ]
        }
        """;
        var handler = new TestHttpMessageHandler(HttpStatusCode.OK, response);
        var api = CreateApi(handler);

        var result = await api.ParcelShopService.GetListAsync(new GetParcelShopsRequest { ZipCode = "3543AG" });

        Assert.That(result.ParcelShops, Has.Count.EqualTo(2));
        Assert.Multiple(() =>
        {
            Assert.That(result.ParcelShops![0].Type, Is.EqualTo(GlsPointType.ParcelShop));
            Assert.That(result.ParcelShops[0].GeoCoordinates!.Lat, Is.EqualTo(52.11));
            Assert.That(result.ParcelShops[0].GeoCoordinates!.Lng, Is.EqualTo(5.04));
            Assert.That(result.ParcelShops[1].Type, Is.EqualTo(GlsPointType.ParcelLocker));
        });
    }

    [Test]
    public async Task GetListAsync_DeserializesBusinessHoursAndDeliveryOptions()
    {
        const string response = """
        {
            "error": false,
            "parcelShops": [
                {
                    "type": "ParcelShop",
                    "businessHours": [
                        { "dayOfWeek": "Ma", "openTime": "09:00", "closedTime": "18:00" }
                    ],
                    "deliveryOptions": [
                        {
                            "title": "Dinsdag 19 mei 2026",
                            "expectedDeliveryDate": "2026-05-19",
                            "subDeliveryOptions": [
                                { "title": "Sub", "expectedDeliveryDate": "2026-05-20" }
                            ]
                        }
                    ]
                }
            ]
        }
        """;
        var handler = new TestHttpMessageHandler(HttpStatusCode.OK, response);
        var api = CreateApi(handler);

        var result = await api.ParcelShopService.GetListAsync(new GetParcelShopsRequest { ZipCode = "3543AG" });

        var shop = result.ParcelShops![0];
        Assert.Multiple(() =>
        {
            Assert.That(shop.BusinessHours, Has.Count.EqualTo(1));
            Assert.That(shop.BusinessHours![0].DayOfWeek, Is.EqualTo("Ma"));
            Assert.That(shop.BusinessHours[0].OpenTime, Is.EqualTo("09:00"));
            Assert.That(shop.BusinessHours[0].ClosedTime, Is.EqualTo("18:00"));
            Assert.That(shop.DeliveryOptions, Has.Count.EqualTo(1));
            Assert.That(shop.DeliveryOptions![0].Title, Is.EqualTo("Dinsdag 19 mei 2026"));
            Assert.That(shop.DeliveryOptions[0].SubDeliveryOptions, Has.Count.EqualTo(1));
            Assert.That(shop.DeliveryOptions[0].SubDeliveryOptions![0].Title, Is.EqualTo("Sub"));
        });
    }
}
