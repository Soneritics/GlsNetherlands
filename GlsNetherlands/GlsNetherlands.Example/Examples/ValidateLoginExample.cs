using GlsNetherlands.Exceptions;

namespace GlsNetherlands.Example.Examples;

public class ValidateLoginExample(GlsNetherlandsApi api) : IExample
{
    public async Task RunAsync()
    {
        Console.WriteLine("Validating login...");

        try
        {
            var apiResult = await api.LoginService.ValidateLoginAsync();

            Console.WriteLine(
                !apiResult.Error
                    ? $"Login validated. Customer: {apiResult.Customers.FirstOrDefault()?.ApiCustomerNo}"
                    : $"Login failed with message: {apiResult.Errors?.Keys.FirstOrDefault()} - {apiResult.Errors?.Values.FirstOrDefault()}");
        }
        catch (UnauthorizedException ex)
        {
            Console.WriteLine($"Login failed with message: {ex.Message}");
        }
    }
}