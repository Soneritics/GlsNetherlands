using GlsNetherlands.Exceptions;

namespace GlsNetherlands.Example.Examples;

public class ReloadCustomerNoExample(GlsNetherlandsApi api) : IExample
{
    public async Task RunAsync()
    {
        Console.WriteLine("Reloading customer no...");

        try
        {
            var customerNo = await api.ReloadCustomerNoAsync();

            Console.WriteLine( $"Customer no reloaded: {customerNo}");
        }
        catch (NotFoundException)
        {
            Console.WriteLine("Customer number unknown.");
        }
    }
}