using System.Net;
using GlsNetherlands.Exceptions;
using GlsNetherlands.Models;
using GlsNetherlands.Models.Requests;
using GlsNetherlands.Tests.TestHelpers;

namespace GlsNetherlands.Tests;

[TestFixture]
public class LabelServiceTests
{
    private static GlsNetherlandsApi CreateApi(TestHttpMessageHandler handler, string? customerNo = "9999999")
    {
        var http = new HttpClient(handler) { BaseAddress = new Uri("https://example.test/") };
        return new GlsNetherlandsApi("user", "pass", test: true, http) { CustomerNo = customerNo };
    }

    [Test]
    public async Task CreateLabelAsync_PostsToCorrectEndpoint_AndInjectsCredentialsAndCustomerNo()
    {
        const string response = """{"error":false,"shipmentTrackingLink":"https://track","units":[]}""";
        var handler = new TestHttpMessageHandler(HttpStatusCode.OK, response);
        var api = CreateApi(handler);

        var request = new CreateLabelRequest
        {
            Shiptype = ShipType.P,
            LabelType = LabelResultType.Pdf,
            Addresses = new DeliveryAddresses
            {
                DeliveryAddress = new DeliveryAddress
                {
                    Name1 = "Test", Street = "Street", ZipCode = "1000AA", City = "City", CountryCode = "NL",
                    AddresseeType = AddresseeType.Private
                }
            },
            Units = [new Unit { UnitId = "1" }]
        };

        var result = await api.LabelService.CreateLabelAsync(request);

        Assert.Multiple(() =>
        {
            Assert.That(handler.LastRequest!.Method, Is.EqualTo(HttpMethod.Post));
            Assert.That(handler.LastRequest!.RequestUri!.ToString(), Does.Contain("Label/Create"));
            Assert.That(handler.LastRequestBody, Does.Contain("\"username\":\"user\""));
            Assert.That(handler.LastRequestBody, Does.Contain("\"password\":\"pass\""));
            Assert.That(handler.LastRequestBody, Does.Contain("\"customerNo\":\"9999999\""));
            Assert.That(handler.LastRequestBody, Does.Contain("\"shiptype\":\"p\""));
            Assert.That(handler.LastRequestBody, Does.Contain("\"labelType\":\"pdf\""));
            Assert.That(handler.LastRequestBody, Does.Contain("\"addresseeType\":\"p\""));
            Assert.That(result.ShipmentTrackingLink, Is.EqualTo("https://track"));
        });
    }

    [Test]
    public async Task CreateLabelAsync_OmitsNullFieldsFromBody()
    {
        var handler = new TestHttpMessageHandler(HttpStatusCode.OK, """{"error":false}""");
        var api = CreateApi(handler);

        await api.LabelService.CreateLabelAsync(new CreateLabelRequest());

        Assert.Multiple(() =>
        {
            Assert.That(handler.LastRequestBody, Does.Not.Contain("\"reference\""));
            Assert.That(handler.LastRequestBody, Does.Not.Contain("\"notificationEmail\""));
            Assert.That(handler.LastRequestBody, Does.Not.Contain("\"services\""));
            Assert.That(handler.LastRequestBody, Does.Not.Contain("\"shippingDate\""));
        });
    }

    [Test]
    public void CreateLabelAsync_ThrowsCustomerNumberUnknown_WhenCustomerNoMissing()
    {
        var handler = new TestHttpMessageHandler(HttpStatusCode.OK, """{"error":false}""");
        var api = CreateApi(handler, customerNo: null);

        Assert.Throws<CustomerNumberUnknownException>(() => _ = api.LabelService);
    }

    [Test]
    public async Task CreateLabelAsync_DeserializesUnitsAndRoutingData()
    {
        const string response = """
        {
            "error": false,
            "units": [
                {
                    "unitId": "uid-1",
                    "unitNo": "12345",
                    "uniqueNo": "abc",
                    "label": "BASE64",
                    "routingData": { "tourNo": "034A", "zipCode": "6932NC" }
                }
            ]
        }
        """;
        var handler = new TestHttpMessageHandler(HttpStatusCode.OK, response);
        var api = CreateApi(handler);

        var result = await api.LabelService.CreateLabelAsync(new CreateLabelRequest());

        Assert.That(result.Units, Has.Count.EqualTo(1));
        var unit = result.Units![0];
        Assert.Multiple(() =>
        {
            Assert.That(unit.UnitId, Is.EqualTo("uid-1"));
            Assert.That(unit.UnitNo, Is.EqualTo("12345"));
            Assert.That(unit.UniqueNo, Is.EqualTo("abc"));
            Assert.That(unit.Label, Is.EqualTo("BASE64"));
            Assert.That(unit.RoutingData, Is.Not.Null);
            Assert.That(unit.RoutingData!.TourNo, Is.EqualTo("034A"));
            Assert.That(unit.RoutingData.ZipCode, Is.EqualTo("6932NC"));
        });
    }

    [Test]
    public async Task ConfirmLabelAsync_PostsCorrectBodyAndEndpoint()
    {
        var handler = new TestHttpMessageHandler(HttpStatusCode.OK, """{"error":false,"transactionId":"00000000-0000-0000-0000-000000000001"}""");
        var api = CreateApi(handler);

        var result = await api.LabelService.ConfirmLabelAsync(new ConfirmLabelRequest
        {
            UnitNo = "1234567890",
            Shiptype = ShipType.P
        });

        Assert.Multiple(() =>
        {
            Assert.That(handler.LastRequest!.RequestUri!.ToString(), Does.Contain("Label/Confirm"));
            Assert.That(handler.LastRequestBody, Does.Contain("\"username\":\"user\""));
            Assert.That(handler.LastRequestBody, Does.Contain("\"password\":\"pass\""));
            Assert.That(handler.LastRequestBody, Does.Contain("\"unitNo\":\"1234567890\""));
            Assert.That(handler.LastRequestBody, Does.Contain("\"shiptype\":\"p\""));
            Assert.That(result.Error, Is.False);
            Assert.That(result.TransactionId, Is.EqualTo(Guid.Parse("00000000-0000-0000-0000-000000000001")));
        });
    }
}
