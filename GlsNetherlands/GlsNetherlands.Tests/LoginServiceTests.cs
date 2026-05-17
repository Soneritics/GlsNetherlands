using System.Net;
using GlsNetherlands.Tests.TestHelpers;

namespace GlsNetherlands.Tests;

[TestFixture]
public class LoginServiceTests
{
    [Test]
    public async Task ValidateLoginAsync_PostsCredentialsAndReturnsCustomers()
    {
        const string response = """
        {
            "error": false,
            "status": "OK",
            "customers": [
                { "apiCustomerNo": "12345", "subjects": [] }
            ]
        }
        """;

        var handler = new TestHttpMessageHandler(HttpStatusCode.OK, response);
        var http = new HttpClient(handler) { BaseAddress = new Uri("https://example.test/") };
        var api = new GlsNetherlandsApi("user", "pass", test: true, http);

        var result = await api.LoginService.ValidateLoginAsync();

        Assert.Multiple(() =>
        {
            Assert.That(handler.LastRequest!.Method, Is.EqualTo(HttpMethod.Post));
            Assert.That(handler.LastRequest!.RequestUri!.ToString(), Does.Contain("Authentication/ValidateLogin"));
            Assert.That(handler.LastRequestBody, Does.Contain("\"username\":\"user\""));
            Assert.That(handler.LastRequestBody, Does.Contain("\"password\":\"pass\""));
            Assert.That(result.Error, Is.False);
            Assert.That(result.Customers, Has.Count.EqualTo(1));
            Assert.That(result.Customers[0].ApiCustomerNo, Is.EqualTo("12345"));
        });
    }

    [Test]
    public void ValidateLoginAsync_ThrowsUnauthorized_On401()
    {
        var handler = new TestHttpMessageHandler(HttpStatusCode.Unauthorized, """{"error":true,"message":"nope"}""");
        var http = new HttpClient(handler) { BaseAddress = new Uri("https://example.test/") };
        var api = new GlsNetherlandsApi("user", "pass", test: true, http);

        Assert.ThrowsAsync<Exceptions.UnauthorizedException>(async () => await api.LoginService.ValidateLoginAsync());
    }

    [Test]
    public void ValidateLoginAsync_ThrowsTooManyRequests_On429()
    {
        var handler = new TestHttpMessageHandler((HttpStatusCode)429, """{"error":true}""");
        var http = new HttpClient(handler) { BaseAddress = new Uri("https://example.test/") };
        var api = new GlsNetherlandsApi("user", "pass", test: true, http);

        Assert.ThrowsAsync<Exceptions.TooManyRequestsException>(async () => await api.LoginService.ValidateLoginAsync());
    }
}
