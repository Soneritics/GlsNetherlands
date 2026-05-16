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
    Console.WriteLine(" 1. ValidateLogin");

    var input = Console.ReadLine();
    switch (input)
    {
        case "1":
            var validateLoginExample = new ValidateLoginExample(api);
            await validateLoginExample.RunAsync();
            break;
        
        default:
            exit = true;
            break;
    }

    Console.ReadKey();
} while (!exit);

return 0;