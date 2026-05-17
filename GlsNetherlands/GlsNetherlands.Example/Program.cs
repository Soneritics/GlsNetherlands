using GlsNetherlands;
using GlsNetherlands.Example.Examples;

Console.WriteLine("Welcome to the Lightspeed.Api examples!");

var username = "";
var password = "";

if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
{
    Console.WriteLine("Provide the credentials to get started");
    return 0;
}

var api = new GlsNetherlandsApi(username, password, true);

var exit = false;
do
{
    Console.Clear();
    Console.WriteLine("Pick an example, any other input exits:");
    Console.WriteLine(" 1. Reload customer number from the API");
    Console.WriteLine(" 2. ValidateLogin");
    Console.WriteLine(" 3. CreateLabel");
    Console.WriteLine(" 4. ConfirmLabel");
    Console.WriteLine(" 5. GetParcelShops");

    var input = Console.ReadLine();
    switch (input)
    {
        case "1":
            var reloadCustomerNoExample = new ReloadCustomerNoExample(api);
            await reloadCustomerNoExample.RunAsync();
            break;
        
        case "2":
            var validateLoginExample = new ValidateLoginExample(api);
            await validateLoginExample.RunAsync();
            break;
        
        case "3":
            var createLabelExample = new CreateLabelExample(api);
            await createLabelExample.RunAsync();
            break;
        
        case "4":
            var confirmLabelExample = new ConfirmLabelExample(api);
            await confirmLabelExample.RunAsync();
            break;
        
        case "5":
            var getParcelShopsExample = new GetParcelShopsExample(api);
            await getParcelShopsExample.RunAsync();
            break;
        
        default:
            exit = true;
            break;
    }

    Console.Write("Press any key to continue...");
    Console.ReadKey();
} while (!exit);

return 0;