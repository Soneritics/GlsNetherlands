using GlsNetherlands.Endpoints;
using GlsNetherlands.Services;
using GlsNetherlands.Services.Interfaces;

namespace GlsNetherlands;

public class GlsNetherlandsApi
{
    public string? CustomerNo { get; set; }

    private string Username { get; set; }
    private string Password { get; set; }
    private HttpClient HttpClient { get; }

    public GlsNetherlandsApi(string username, string password, bool test = false, HttpClient? httpClient = null)
    {
        var baseUrl = test
            ? TestEndpoints.BaseUrl
            : ProductionEndpoints.BaseUrl;
        
        Username = username;
        Password = password;
        
        HttpClient = httpClient ?? new HttpClient();
        HttpClient.BaseAddress = new Uri(baseUrl);
    }

    public ILoginService LoginService => field ??= new LoginService(Username, Password, HttpClient);
}