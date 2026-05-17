using GlsNetherlands.Endpoints;
using GlsNetherlands.Exceptions;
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

    public ILabelService LabelService => field ??= new LabelService(
        Username,
        Password,
        CustomerNo ?? throw new CustomerNumberUnknownException("Customer number not set, call ReloadCustomerNoAsync() first"),
        HttpClient);

    public IParcelShopService ParcelShopService => field ??= new ParcelShopService(Username, Password, HttpClient);

    public async Task<string> ReloadCustomerNoAsync()
    {
        var loginResult = await LoginService.ValidateLoginAsync();
        CustomerNo = loginResult.Customers.FirstOrDefault()?.ApiCustomerNo
            ?? throw new NotFoundException();

        return CustomerNo;
    }
}